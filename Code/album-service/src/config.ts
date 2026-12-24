export interface AppConfig {
  port: number;
  bandServiceUrl: string;
}

export function loadConfig(environment: NodeJS.ProcessEnv = process.env): AppConfig {
  const port = Number(environment.PORT ?? "3000");

  if (!Number.isInteger(port) || port < 1 || port > 65535) {
    throw new Error("PORT muss eine ganze Zahl zwischen 1 und 65535 sein.");
  }

  return {
    port,
    bandServiceUrl: environment.BAND_SERVICE_URL ?? "http://localhost:5000"
  };
}
