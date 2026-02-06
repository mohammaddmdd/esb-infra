
export class ApiCreateModel {
  id: number;
  requestTimeout: string;
  apiName: string;
  apiUrl: string;
  soapAction: string;
  operationId: string;
  isActive: boolean;
  methodType: number;
  noLogItems: string;
  soapOutputTag: string;
  mediatorNamespace: string;
  irreversibleMediator: string;
  zone: string;
  skipFailedReverse: boolean;
  executeMode: number;
  enableCaching: boolean;
  cacheValidResponse: string;
  cacheExpireTime: string;
  cacheId: string;
  enableTransactionGroup: boolean;
  countTransactionGroup: number;
  reverseGroupConfig: number;
  enableTransactionReverseGroup: boolean;
  description: string;
  insertRequestBody: boolean;
  insertResponseBody: boolean;
  isCircuitBreakerActive: boolean;
  circuitBreakerFailingHttpStatusCodes: string;
  circuitBreakerFailureTreshholdOnClosedState: number;
  circuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds: number;
  rsCodePath: string;
  sendAckBeforeProcess: boolean;
  sendAckBeforeProcessUI: number;
}

