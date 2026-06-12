export interface AuditLogResponse {
  id: string;
  timestamp: string;
  entityName: string;
  entityId: string;
  action: string;
  description: string;
  userId: string;
  userEmail: string;
}
