
export class Area {
  public id?: number;
  public name?: string;
}

export class AreaResult {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: Area[] = []
}


