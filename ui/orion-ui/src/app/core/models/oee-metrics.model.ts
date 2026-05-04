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
  status: 'Running' | 'Down' | 'Idle';
}
