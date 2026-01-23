
export enum SectionId {
  EXECUTIVE = 'EXECUTIVE',
  DESIGN = 'DESIGN',
  ARCHITECTURE = 'ARCHITECTURE',
  CODE = 'CODE',
  MODELS = 'MODELS',
  BUILD = 'BUILD'
}

export interface BlueprintSection {
  id: SectionId;
  title: string;
  icon: string;
}
