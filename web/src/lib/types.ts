export type LiveSample = {
    timestamp: Date;
    cpuTotal: number;
    ramUsedMb: number;
    ramTotalMb: number;
    ramUsedPercent: number;
    cpuTempCelsius?: number;
}

export type StaticMetrics = {
    uptime: string;
    diskUsedGb: number;
    diskTotalGb: number;
}