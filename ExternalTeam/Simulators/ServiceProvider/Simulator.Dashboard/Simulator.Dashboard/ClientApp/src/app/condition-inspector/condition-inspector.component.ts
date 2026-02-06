import {Condition} from "../_models/condition";
import {KeyCell} from "../_models/enums/keyCell";
import {Operator} from "../_models/enums/operator";
import {Component, Input, OnInit} from '@angular/core';

@Component({
  selector: 'condition-inspector',
  templateUrl: './condition-inspector.component.html',
  styleUrls: ['./condition-inspector.component.css']
})
export class ConditionInspectorComponent implements OnInit {

  ngOnInit(): void {
  }

  constructor() {
  }

  public data: Condition = {
    description: "",
    parentId: null,
    ignoreCase: true,
    keyCell: null,
    operator: null,
    keyValue: "",
    scenarioId: null,
    id: 0,
    key: 0
  };
  _selectedNode: go.Node | any;

  @Input()
  public model: go.Model | any;

  @Input()
  get selectedNode() {
    return this._selectedNode;
  };

  set selectedNode(node: go.Node) {
    if (node && node != null) {
      this._selectedNode = node;

      this.data.description = this._selectedNode.data.description;
      this.data.parentId = this._selectedNode.data.parentId;
      this.data.keyCell = this._selectedNode.data.keyCell;
      this.data.operator = this._selectedNode.data.operator;
      this.data.keyValue = this._selectedNode.data.keyValue;
      this.data.ignoreCase = this._selectedNode.data.ignoreCase;
    } else {
      this._selectedNode = null;
    }
  }

  getKeyCell() {
    return [
      {name: 'Header'},
      {name: 'Body'},
      {name: 'QueryString'}
    ];
  }
  ignoreValue = true;
  operator = Operator;
  operators = Object.keys(this.operator);
  keyCell = KeyCell;
  keyCells = Object.keys(this.keyCell);

  onCommitForm() {
    this.data.ignoreCase = this.ignoreValue;
    this.model?.startTransaction();
    this.model?.set(this.selectedNode.data, 'name', this.data.description);
    this.model?.set(this.selectedNode.data, 'parentId', this.data.parentId);
    this.model?.set(this.selectedNode.data, 'operator', this.data.operator);
    this.model?.set(this.selectedNode.data, 'keyCell', this.data.keyCell);
    this.model?.set(this.selectedNode.data, 'keyValue', this.data.keyValue);
    this.model?.set(this.selectedNode.data, 'ignoreCase', this.data.ignoreCase);
    // this.conditionService.save(this.data);
    this.model?.commitTransaction();
  }


  changeIgnore() {
    this.ignoreValue = !this.ignoreValue;
    this.data.ignoreCase = !this.data.ignoreCase
  }
}
