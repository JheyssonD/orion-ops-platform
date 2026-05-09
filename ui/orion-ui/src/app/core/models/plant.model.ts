export interface PlantFeature {
  featureId: string;
}

export interface Plant {
  id: string;
  name: string;
  identifier: string; // Slug para URLs industriales
  isActive: boolean;
  createdAt: Date;
  features: string[]; // Simplificado para el frontend como array de strings
}

export interface CreatePlantRequest {
  name: string;
  identifier: string;
  features: string[];
}

export interface UpdatePlantRequest {
  name: string;
  isActive: boolean;
  features: string[];
}
