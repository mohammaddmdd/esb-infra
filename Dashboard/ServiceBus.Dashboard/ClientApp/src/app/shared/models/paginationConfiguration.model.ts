import { PaginationInstance } from "ngx-pagination";

export class PaginationConfiguration
{
  public filter: string;
  public maxSize: number;
  public directionLinks: boolean = true;
  public autoHide: boolean = true;
  public responsive: boolean = true;
  public config: PaginationInstance;
  public labels: PaginationLabels;
}

export class PaginationLabels {

  public previousLabel: string;
  public nextLabel: string;
  public screenReaderPaginationLabel: string;
  public screenReaderPageLabel: string;
  public screenReaderCurrentLabel: string;

}
