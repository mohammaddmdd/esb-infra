
export class ApplyAllModel {
  public action: number
  public dest: string
  public cpuCount: string
  public withRestore: boolean
  constructor(private _action: number, private _dest: string, private _cpuCount: string, private _withRestore: boolean) {
    this.action = _action;
    this.dest = _dest;
    this.cpuCount = _cpuCount;
    this.withRestore = _withRestore;
  }

}


