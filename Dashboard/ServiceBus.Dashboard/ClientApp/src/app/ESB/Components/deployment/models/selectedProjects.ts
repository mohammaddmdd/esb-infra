
export class SelectedProjects {
  public source: string
  public dest: string
  public projects: string[];
  public cpuCount: string;
  public withRestore: boolean;


  constructor(private _source: string, private _dest: string, private _projects: string[], private _cpuCount: string = "0", private _withRestore: boolean = false) {
    this.source = _source;
    this.dest = _dest;
    this.projects = _projects;
    this.cpuCount = _cpuCount;
    this.withRestore = _withRestore;
  }

}
