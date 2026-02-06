import {Postman} from "./postman";

export class HarimSignEncResult {
  public signature?: string
  public signedHeaders?: string
  public isSuccess?: boolean
  public body?: string
  public authorizationHeader?: string
  public canonicalRs?: string
  public postmanData?: string
}
