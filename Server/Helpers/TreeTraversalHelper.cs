namespace Server.Helpers;

/// <summary>
/// Hjälpklass för att bygga trädstrukturer, till exempel en mappstruktur.
/// Kan begränsa hur djupt trädet byggs och skyddar mot oändliga loopar.
/// </summary>
public static class TreeTraversalHelper
{
    /// <summary>
    /// En nod i trädet. Har ett (generiskt) id, ett namn och en lista med barnnoder.
    /// </summary>
    public sealed record TreeNode<TId>(
        TId Id,
        string Name,
        List<TreeNode<TId>> Children
    );

    /// <summary>
    /// Bygger ett träd från en rotnod.
    /// Du skickar in en funktion som vet hur man hämtar barnen för en given nod.
    /// </summary>
    public static async Task<TreeNode<TId>> BuildTreeAsync<TId>(
        TId rootId,
        string rootName,
        Func<TId, CancellationToken, Task<IReadOnlyCollection<(TId Id, string Name)>>> getChildrenAsync,
        int? maxDepth,
        CancellationToken ct = default)
        where TId : notnull
    {
        if (maxDepth is < 0)
            throw new ArgumentOutOfRangeException(nameof(maxDepth), "maxDepth cannot be negative.");

        // visited håller koll på vilka noder vi är inne i just nu (aktiv stig nedåt).
        // Används för att stoppa oändliga loopar om datan råkar bilda en cirkel.
        // Exempel:
        // visited.Add(1);  // true,  läggs till
        // visited.Add(2);  // true,  läggs till
        // visited.Add(1);  // false, fanns redan (cirkel!)
        var visited = new HashSet<TId>();

        return await BuildNodeRecursiveAsync(
            nodeId: rootId,
            nodeName: rootName,
            depth: 0,
            maxDepth: maxDepth,
            getChildrenAsync: getChildrenAsync,
            visited: visited,
            ct: ct);
    }

    /// <summary>
    /// Omvandlar ett färdigbyggt träd till ett annat format, till exempel en DTO.
    /// Anropar <paramref name="projector"/> för varje nod, nedifrån och upp.
    /// </summary>
    public static TOut ProjectTree<TId, TOut>(
        TreeNode<TId> root,
        Func<TreeNode<TId>, IReadOnlyList<TOut>, TOut> projector)
        where TId : notnull
    {
        // Steg 1: omvandla alla barn rekursivt (löven omvandlas först).
        var mappedChildren = root.Children
            .Select(child => ProjectTree(child, projector))
            .ToList();

        // Steg 2: omvandla den här noden, med de redan omvandlade barnen.
        return projector(root, mappedChildren);
    }

    // Rekursiv hjälpmetod. Kallas för varje nod när trädet byggs.
    // "depth" håller koll på hur långt ner vi är just nu.
    private static async Task<TreeNode<TId>> BuildNodeRecursiveAsync<TId>(
        TId nodeId,
        string nodeName,
        int depth,
        int? maxDepth,
        Func<TId, CancellationToken, Task<IReadOnlyCollection<(TId Id, string Name)>>> getChildrenAsync,
        HashSet<TId> visited,
        CancellationToken ct)
        where TId : notnull
    {
        // Kolla om vi redan är inne i den här noden (cirkelskydd).
        // visited.Add() returnerar false om id:t redan finns i setet.
        var alreadyVisiting = !visited.Add(nodeId);
        if (alreadyVisiting)
            return EmptyNode(nodeId, nodeName);

        try
        {
            // Kolla om vi nått maxdjupet. I så fall returnerar vi noden utan barn.
            var depthLimitReached = maxDepth.HasValue && depth >= maxDepth.Value;
            if (depthLimitReached)
                return EmptyNode(nodeId, nodeName);

            // Hämta barnen för den här noden.
            var rawChildren = await getChildrenAsync(nodeId, ct);

            // Bygg varje barn rekursivt (metoden anropar sig själv med depth + 1).
            var childNodes = new List<TreeNode<TId>>(rawChildren.Count);
            foreach (var child in rawChildren)
            {
                ct.ThrowIfCancellationRequested();

                var childNode = await BuildNodeRecursiveAsync(
                    nodeId: child.Id,
                    nodeName: child.Name,
                    depth: depth + 1,
                    maxDepth,
                    getChildrenAsync,
                    visited,
                    ct);

                childNodes.Add(childNode);
            }

            return new TreeNode<TId>(nodeId, nodeName, childNodes);
        }
        finally
        {
            // Ta bort noden när vi lämnar den.
            // Det gör att samma id kan finnas i en annan gren av trädet,
            // men aldrig i en loop på samma stig.
            visited.Remove(nodeId);
        }
    }

    // Hjälpmetod: returnerar en nod utan barn.
    // Används vid djupgräns eller cirkelskydd.
    private static TreeNode<TId> EmptyNode<TId>(TId nodeId, string nodeName)
        => new(nodeId, nodeName, new List<TreeNode<TId>>());
}