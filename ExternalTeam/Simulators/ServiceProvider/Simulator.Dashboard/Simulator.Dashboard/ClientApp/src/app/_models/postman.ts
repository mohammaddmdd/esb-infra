export class Postman {
  info: PostmanInfo;
  item: PostmanItem[];
}

export class PostmanItem {
  name: string;
  request: RequestPostmanData;
  response?: any;
}

export class PostmanInfo {
  postman_id: string;
  name: string;
  schema: string;
}

class RequestPostmanData {
  method: string;
  header: PostmanHeader[];
  body: Body;
  url: PostmanUrl;
}


export class PostmanUrl {
  raw: string;
  protocol: string;
  host: string[];
  port: string;
  path: string[];
  query?: any;
}

class PostmanHeader {
  key: string;
  value: string;
  type: string;
}
