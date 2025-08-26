export type LiveSample = {
    timestamp: Date;
    cpuTotal: number;
    ramUsedMb: number;
    ramTotalMb: number;
    ramUsedPercent: number;
    cpuTempCelsius?: number;
    gpuTempCelsius?: number;
    socTempCelsius?: number;
}