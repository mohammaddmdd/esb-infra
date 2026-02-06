
export class BranchModel {
  public source: string
  public dest: string
  constructor(private _source: string, private _dest: string) {
    this.source = _source;
    this.dest = _dest;
  }

}
