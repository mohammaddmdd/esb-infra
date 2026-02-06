import { BaseModel } from "../base.Model";

export class KeysAndDataResult extends BaseModel {
  public keys: string[];
  public keyWithData: KeyWithData[];
}

export class BaseRedisInputModel {
  public insertDate: Date;
  public providerType: string;
}

export class KeyWithData extends BaseRedisInputModel {
  public key: string;
  public value: string;
  public redisType: number;
}

export class CacheToolPatternModel extends BaseModel {
  public pattern: string;
  public isFetchData: boolean;
  public redisType: number;
}


export class DelKeyModel {
  public keys: string[];
  public redisType: number;
}

export class CacheToolKeysModel extends BaseModel {
  public keys: string[];
}
