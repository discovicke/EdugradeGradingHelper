import {ConflictEnum} from '../models/conflict-enum.models';

export interface ConflictRequest {
  id: number;
  name: string;
  parentId: number;
  conflictEnum: ConflictEnum;
}
