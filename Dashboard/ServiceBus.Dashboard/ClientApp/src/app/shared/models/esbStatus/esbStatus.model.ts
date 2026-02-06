import { BaseModel } from "./../base.Model";

export class esbStatusModel extends BaseModel {
  public status: string;
  public totalDuration: string
  public esbStatusItems: esbStatusItem[];
}


export class esbStatusItem extends BaseModel {
  public name: string;
  public status: string;
  public description: string;
  public exception: string;
  public data: any;
  public dataString: string;

}

