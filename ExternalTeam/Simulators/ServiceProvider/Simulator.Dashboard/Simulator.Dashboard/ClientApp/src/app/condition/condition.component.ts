import {ActivatedRoute} from "@angular/router";
import {Component, OnInit, ViewChild} from '@angular/core';
import {AuthorizationService} from "../_services/authorization.service";
import {ConditionDiagramComponent} from "../condition-diagram/condition-diagram.component";

@Component({
  selector: 'app-condition',
  templateUrl: './condition.component.html',
  styleUrls: ['./condition.component.css'],
})
export class ConditionComponent implements OnInit {


  constructor(private route: ActivatedRoute) {
    this.selectedScenarioId = this.route.snapshot.params['id'];

  }

  @ViewChild(ConditionDiagramComponent) child: ConditionDiagramComponent;

  async ngOnInit() {
  }

  selectedScenarioId: number;

  public selectedNode: any;

  setSelectedNode(node: any) {
    this.selectedNode = node;
  }


}


