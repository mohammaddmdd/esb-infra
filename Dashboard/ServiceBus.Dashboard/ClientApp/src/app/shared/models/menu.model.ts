export class MenuModel {

  constructor(public id: number, public name: string, public url: string, public action: string, public category: string, public parentId: number, public hasChild: boolean) {
  }
}
