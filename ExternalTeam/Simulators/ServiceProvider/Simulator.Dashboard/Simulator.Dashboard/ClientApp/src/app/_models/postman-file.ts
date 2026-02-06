export class PostmanFile {
  info: InfoPostman;
  item: ItemPostman[];
}

export class InfoPostman {
  _postman_id: string;
  name: string;
  schema: string;
}

export class ItemPostman {
  name: string;
  request: RequestPostman;
  response?: any;
}

export class RequestPostman {
  method: string;
  header: any[];
  body: BodyPostman;
  url: UrlPostman;
}
export class BodyPostman {
  mode: string;
  raw: string;
}

export class UrlPostman {
  raw: string;
  protocol: string;
  host: string[];
  port: string;
  path: string[];
  query: any[];
}






