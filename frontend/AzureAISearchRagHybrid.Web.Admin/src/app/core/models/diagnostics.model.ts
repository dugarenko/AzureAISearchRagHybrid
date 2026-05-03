export interface DiagnosticsResult {
  isHealthy: boolean;
  status: string;
  components: ComponentHealth[];
  checkedAt: string;
}

export interface ComponentHealth {
  name: string;
  isHealthy: boolean;
  errorMessage?: string;
  responseTimeMs: number;
}
