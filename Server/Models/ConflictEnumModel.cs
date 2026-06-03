namespace Server.Models;

/// <summary>
/// Anger hur en filkonflikt ska lösas när en fil med samma namn redan finns i målmappen.
/// <list type="bullet">
///   <item><description><b>Overwrite</b> – Ersätter den befintliga filens innehåll med den nya filen.</description></item>
///   <item><description><b>AutoRename</b> – Ger den nya filen ett unikt namn automatiskt, t.ex. "dokument (1).pdf".</description></item>
///   <item><description><b>ManualRename</b> – Frontend har angett ett nytt unikt namn; kastar fel om namnet ändå krockar.</description></item>
/// </list>
/// Om <c>ConflictResolution</c> är null görs ingen konflikthantering.
/// </summary>
public enum ConflictEnum
{
    Overwrite,
    AutoRename,
    ManualRename,
}
