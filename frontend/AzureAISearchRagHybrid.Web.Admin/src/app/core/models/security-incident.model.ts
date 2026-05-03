export type SecurityIncidentType = 'TokenTheft';
export type SecurityIncidentStatus = 'Active' | 'Acknowledged' | 'Resolved';

export interface SecurityIncident {
  id: number;
  type: SecurityIncidentType;
  status: SecurityIncidentStatus;
  userId: number;
  userEmail: string;
  detectedAt: string;
  ipAddress: string | null;
  details: string | null;
  acknowledgedAt: string | null;
  acknowledgedBy: string | null;
  resolvedAt: string | null;
  resolvedBy: string | null;
  resolutionNote: string | null;
}

export interface ResolveIncidentRequest {
  resolutionNote?: string;
}
