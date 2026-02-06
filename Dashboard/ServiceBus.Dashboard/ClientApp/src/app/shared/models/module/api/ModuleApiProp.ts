
export class ModuleApiProp {
  public id: string;
  public name: string;
  public defaultValue: string;
  public description: string;
  public temp: string;

  constructor(id: string = "", name: string = "", defaultValue: string = "", description: string = "", temp: string = "") {
    this.id = id;
    this.name = name;
    this.defaultValue = defaultValue;
    this.description = description;
    this.temp = temp;
  }
}