export enum MachineStatus {
  RUNNING = 'Running',
  DOWN = 'Down',
  IDLE = 'Idle'
}

export interface Shift {
  id: string;
  name: string;
  startTime: string;
  endTime: string;
}

export interface ParetoItem {
  name: string;
  value: number;
}

export interface OeeMetrics {
  machineName: string;
  currentShiftName: string;
  availability: number;
  performance: number;
  quality: number;
  oee: number;
  totalTime: string;
  downtime: string;
  totalProduced: number;
  totalScrap: number;
  topDowntimeReasons: ParetoItem[];
  topDefects: ParetoItem[];
  status: MachineStatus;
}
