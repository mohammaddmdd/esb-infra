import * as go from "gojs";
import {ObjectData, Part} from "gojs";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {Condition, ConditionResult} from "../_models/condition";
import {Component, EventEmitter, OnInit, Output} from '@angular/core';
import {ConditionModalComponent} from "../condition-modal/condition-modal.component";
import {ActivatedRoute, Router} from "@angular/router";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";
import {SimulatorState} from "../_models/enums/simulator-state";
import {GlobalService} from "../_services/global-service";
import * as jQuery from "jquery";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";

const $ = go.GraphObject.make;
const defaultItems: BreadCrumbItem[] = [
  {
    text: "Modules",
    title: "Modules",
    icon: "home",
  },
  {
    text: "Apis",
    title: "Apis",
  },
  {
    text: "Scenarios",
    title: "Scenarios",
  },
  {
    text: "Conditions",
    title: "Conditions",
  }
];
const controllerName = "Condition"

@Component({
  selector: 'condition-diagram',
  templateUrl: './condition-diagram.component.html',
  styleUrls: ['./condition-diagram.component.css']
})

export class ConditionDiagramComponent implements OnInit {


  public model: go.Model;
  @Output() public nodeClicked = new EventEmitter();

  constructor(
    private modalService: NgbModal,
    private router: Router,
    private route: ActivatedRoute,
    private globalService: GlobalService<ConditionResult>,
  ) {
    this.selectedScenarioId = this.route.snapshot.params['id'];
    this.selectedApiId = this.route.snapshot.params['apiId'];
    this.selectedModuleId = this.route.snapshot.params['moduleId'];
  }

  dataRole: number | undefined;

  currentUserRole = localStorage.getItem("role");
  scenarioRoleId: any = localStorage.getItem("scenarioRoleId");

  ngOnInit(): void {

    this.getFetch();
  }

  selectedScenarioId: number;
  selectedApiId: number;
  selectedModuleId: number;
  conditions: Condition[];
  isError: boolean = false;
  errorMessage: string;
  showBtn = localStorage.getItem("showBtnInCondition");

  getFetch() {
    this.globalService.fetch(this.selectedScenarioId, `${controllerName}/GetConditions`)
      .then(d => {
        let res = d as unknown as ConditionResult;
        if (res.isSuccess) {
          this.conditions = res.resultData;
          if (res.resultData.length > 0)
            this.dataRole = this.conditions[0].role;
          else
            this.dataRole = this.scenarioRoleId;
        } else {
          if (res.failureType == 4) {
            this.router.navigate(["../forbidden"]);
            return;
          }
        }
      })
      .then(() => {
        this.getModel()
      })
      .then(() => {
        this.setConditionDiagram()
      })
  }

  getModel() {
    let conditions: Array<ObjectData> = [];
    let linkConditionDataArray = [];
    if (!(this.conditions === undefined || this.conditions.length == 0)) {
      for (let i = 0; i < this.conditions.length; i++) {
        let condition = this.conditions[i] as ObjectData;
        conditions.push(
          {
            'key': condition.key,
            'description': condition.description,
            'parentId': condition.parentId,
            'operator': condition.operator,
            'keyCell': condition.keyCell,
            'keyValue': condition.keyValue,
            'ignoreCase': condition.ignoreCase,
            'isInclusive': condition.isInclusive
          },
        );
        if (condition.parentId !== null) {
          linkConditionDataArray.push({'from': condition.parentId, 'to': condition.key});
        }
        // if (condition.parentId === null && condition.operator !== null) {
        //   condition.toLinkable = false;
        //   condition.to = false;
        //   linkConditionDataArray.push({'toLinkable': false});
        // }
      }
    } else {
      conditions.push(
        {
          'key': 1,
          'ID': 1
        });
    }
    this.model = new go.GraphLinksModel(conditions, linkConditionDataArray);

  }

  setConditionDiagram() {
    let diagram = $(go.Diagram, 'myDiagramDiv',
      {

        "clickCreatingTool.archetypeNodeData": { // allow double-click in background to create a new node
          description: null,
          ID: null,
          parentId: null,
          operator: null,
          keyCell: null,
          keyValue: null,
          ignoreCase: null,
          isInclusive: null
        },

        "clickCreatingTool.insertPart": function (loc: any) {
          let node = go.ClickCreatingTool.prototype.insertPart.call(this, loc);
          let nodeDiagram = node.diagram;
          // if (node !== null) {
          nodeDiagram?.select(node);
          nodeDiagram?.commandHandler?.scrollToPart(node);
          // }
          diagram.raiseDiagramEvent("ObjectDoubleClicked", node);
          // return node;
        },
        layout:
          $(go.TreeLayout,
            {
              treeStyle: go.TreeLayout.StyleLastParents,
              arrangement: go.TreeLayout.ArrangementHorizontal,
              angle: 90,
              layerSpacing: 35,
              alternateAngle: 90,
              alternateLayerSpacing: 35,
              alternateAlignment: go.TreeLayout.AlignmentBus,
              alternateNodeSpacing: 20
            }),
        'undoManager.isEnabled': true,
      }
    );

    let partContextMenu =
      $("ContextMenu",
        $("ContextMenuButton",
          $(go.TextBlock, "Remove node"),
          {
            click: function (e: any, obj: any) {
              // remove the whole subtree, including the node itself
              let node = obj.part.adornedPart;

              if (node !== null) {
                diagram.startTransaction("remove dept");
                diagram.removeParts(node.findTreeParts(), true);
                diagram.commitTransaction("remove dept");
              }
            },

          }
        )
      );
    diagram.linkTemplate =
      $(go.Link,
        {
          routing: go.Link.JumpOver,//.Orthogonal,  // Orthogonal routing
          corner: 10,
          curve: go.Link.JumpOver,
          //toShortLength: 4,
          // relinkableFrom: false,
          // relinkableTo: false,
          //reshapable: true,
          //resegmentable: true,
          //selectionAdorned: false
        },
        $(go.Shape,  // the highlight shape, normally transparent
          {isPanelMain: true, strokeWidth: 8, stroke: "transparent", name: "HIGHLIGHT"}),
        $(go.Shape,  // the link path shape
          {isPanelMain: true, stroke: "gray", strokeWidth: 2},
          new go.Binding("stroke", "isSelected", function (sel) {
            return sel ? "dodgerblue" : "gray";
          }).ofObject()),
        $(go.Shape,  // the arrowhead
          {toArrow: "standard", strokeWidth: 0, fill: "gray"}),
        $(go.Panel, "Auto",  // the link label, normally not visible
          {visible: false, name: "LABEL", segmentIndex: 2, segmentFraction: 0.5},
          new go.Binding("visible", "visible").makeTwoWay(),
          $(go.Shape, "RoundedRectangle",  // the label shape
            {fill: "#F8F8F8", strokeWidth: 0}))
      );

    // diagram.addDiagramListener("LinkDrawn", (e) => {
    //   let toNode = e.subject.toNode?.data;
    //
    //
    //   if (toNode.parentId === null && toNode.operator !== null && toNode.keyCell === null) {
    //
    //     this.diagramIsError();
    //     // diagramErrorMessage("You can't add link to root node!");
    //     diagram.rollbackTransaction();
    //   }
    // });
    diagram.nodeTemplate =

      $(go.Node, 'Auto',
        // for sorting, have the Node.text be the data.name
        new go.Binding('text', 'name'),

        // bind the Part.layerName to control the Node's layer depending on whether it isSelected
        new go.Binding('layerName', 'isSelected', function (sel) {
          return sel ? 'Foreground' : '';
        }).ofObject(),
        // define the node's outer shape
        $(go.Shape, 'RoundedRectangle',
          {
            name: "SHAPE", fill: "#F8FFF8", stroke: '#F8FFF8', strokeWidth: 2.5,
            // set the port properties:
            portId: "", fromLinkable: true, toLinkable: true, cursor: "pointer"//,
            //toMaxLinks: 1
          },
          new go.Binding('', '', function (node) {

            // modify the fill based on the tree depth level;
            let levelColors = ["#98C9BB", "#79A29D", "#5B8388", "#436571", "#2F4858"
            ];


            diagram.layout.commitNodes = function () {

              go.TreeLayout.prototype.commitNodes.call(diagram.layout);  // do the standard behavior
              // then go through all of the vertexes and set their corresponding node's Shape.fill
              // to a brush dependent on the TreeVertex.level value
              diagram.layout.network?.vertexes.each(function (v: any) {
                let level = v.level % (levelColors.length);
                let color = levelColors[level];
                if (v.childrenCount > 0) {
                  color = "#E1C340"
                }
                let shape = v.node.findObject("SHAPE");
                if (shape) shape.stroke = $(go.Brush, "Linear", {
                  0: color,
                  1: go.Brush.lightenBy(color, 0.05),
                  start: go.Spot.Left,
                  end: go.Spot.Right
                });
              });
            };
          }).ofObject()
        ),

        $(go.Panel, 'Horizontal',
          $(go.Panel, 'Table',
            {
              maxSize: new go.Size(250, 999),
              margin: new go.Margin(6, 20, 10, 30),
              defaultAlignment: go.Spot.LeftCenter
            },
            $(go.RowColumnDefinition, {column: 2, width: 4}),
            $(go.TextBlock, textStyle(),  // the name
              {
                row: 0, column: 0, columnSpan: 5,
                font: '12pt Segoe UI,sans-serif',
                editable: false,
                isMultiline: false,
                minSize: new go.Size(10, 16)
              },
              new go.Binding('text', 'name').makeTwoWay()),


            $(go.TextBlock, textStyle(),
              {
                name: 'parent',
                row: 1, column: 0, columnSpan: 2,
              }, // we include a name so we can access this TextBlock when deleting Nodes/Links
              new go.Binding('text', 'parent', function (v) {
                if (v === null) {
                  return;
                }
                return 'Parent Id : ' + v;
              })),


            $(go.TextBlock, textStyle(),
              {
                name: 'operator',
                row: 1, column: 1, columnSpan: 1,
              },
              new go.Binding('text', 'operator', function (v) {
                if (v === null) {
                  return;
                }
                return 'Operator : ' + v;
              })),

            $(go.TextBlock, textStyle(),
              {
                name: 'keyCell',
                row: 1, column: 1, columnSpan: 1,
              },
              new go.Binding('text', 'keyCell', function (v) {

                if (v === null) {
                  return;
                }
                return 'Key Cell: ' + v;

              })),

            $(go.TextBlock, textStyle(),
              {
                name: 'ignoreCase',
                row: 2, column: 0, columnSpan: 2,
              },
              new go.Binding('text', 'ignoreCase', function (v) {
                if (v === null) {
                  return;
                }
                return 'Ignore Case: ' + v;
              })),


            $(go.TextBlock, textStyle(),  // the comments
              {
                row: 3, column: 0, columnSpan: 5,
                font: 'italic 9pt sans-serif',
                wrap: go.TextBlock.WrapFit,
                // editable: true,  // by default newlines are allowed
                minSize: new go.Size(10, 14)
              },
              new go.Binding('text', 'comments').makeTwoWay()),
            {
              // toolTip:
              //   $("ToolTip",
              //     $(go.TextBlock, {margin: 24},  // the tooltip shows the result of calling nodeInfo(data)
              //       new go.Binding("text", "", nodeInfo))
              //   ),
              // this context menu Adornment is shared by all nodes
              contextMenu: partContextMenu
            }
          )  // end Table Panel
        ) // end Horizontal Panel
      );  // end Node

    diagram.model = this.model;
    // when the selection changes, emit event to app-component updating the selected node
    diagram.addDiagramListener('ChangedSelection', (e) => {
      let node = diagram.selection.first();

      if (node !== null) {
        let nodeData = node.data;
        let obj = diagram.model.nodeDataArray.find(x => x.key === nodeData.to) as ObjectData;
        if (obj != undefined && obj != null) {

          (diagram.model.nodeDataArray.find(x => x.key === nodeData.to) as ObjectData).parentId = nodeData.from;

        }
        this.nodeClicked.emit(node);
      }
    });

    diagram.addDiagramListener("ObjectDoubleClicked", (e) => {
      let item = e.subject.part.ob as Condition;
      const modalRef = this.modalService.open(ConditionModalComponent);
      modalRef.componentInstance.data = item;
      modalRef.componentInstance.model = item;
      modalRef.componentInstance.selectedApiId = this.selectedApiId;

      modalRef.componentInstance.currentUserRole = this.currentUserRole;
      modalRef.componentInstance.dataRole = this.dataRole;

      modalRef.componentInstance.passEntry.subscribe((res: any) => {
        let myCond = res as Condition;
        let linkConditionDataArray = [];
        for (let i = 0; i < this.model.nodeDataArray.length; i++) {
          if (myCond.key === this.model.nodeDataArray[i].key) {
            this.model.nodeDataArray[i].ignoreCase = myCond.ignoreCase;
            this.model.nodeDataArray[i].isInclusive = myCond.isInclusive;
            this.model.nodeDataArray[i].operator = myCond.operator;
            this.model.nodeDataArray[i].keyCell = myCond.keyCell;
            this.model.nodeDataArray[i].keyValue = myCond.keyValue;
            this.model.nodeDataArray[i].description = myCond.description;
          }
          if (this.model.nodeDataArray[i].key < 0) {
            let id: number = 1;
            if (this.model.nodeDataArray.length <= 1) {

              diagram.model.nodeDataArray[diagram.model.nodeDataArray.length - 1].key = id;
              diagram.model.nodeDataArray[diagram.model.nodeDataArray.length - 1].ID = id;
            } else {
              id = diagram.model.nodeDataArray[diagram.model.nodeDataArray.length - 2].key + 1;
              diagram.model.nodeDataArray[diagram.model.nodeDataArray.length - 1].key = id;
              diagram.model.nodeDataArray[diagram.model.nodeDataArray.length - 1].ID = id;
            }
            let selectionData = diagram.selection.first()?.data;
            let pointNode = diagram.model.nodeDataArray.find(x => x.key === selectionData.to) as ObjectData;
            if (pointNode !== undefined) {
              linkConditionDataArray.push({'from': this.model.nodeDataArray[i].parentId, 'to': id});
            }
            if (this.model.nodeDataArray[i].key > 0) {
              if (this.model.nodeDataArray[i].parentId !== null) {

                linkConditionDataArray.push({
                  'from': this.model.nodeDataArray[i].parentId,
                  'to': this.model.nodeDataArray[i].key
                });
              }
            }
            // if (isParentStatement(this.model.nodeDataArray[i].parentId)) {
            //   this.isError = true;
            //   this.errorMessage = `You can't add a child to statements with ID = ${this.model.nodeDataArray[i].parentId}`;
            // }
          } else if (this.model.nodeDataArray[i].parentId !== null)
            linkConditionDataArray.push({
              'from': this.model.nodeDataArray[i].parentId,
              'to': this.model.nodeDataArray[i].key
            });

          // if (diagram.model.nodeDataArray[i].parentId === null && diagram.model.nodeDataArray[i].operator !== null) {
          //   diagram.model.nodeDataArray[i].toLinkable = false;
          // }
        }
        diagram.model = new go.GraphLinksModel(this.model.nodeDataArray, linkConditionDataArray);//.removeLinkData();
      });
    })
    document.getElementById('zoomToFit')?.addEventListener('click', () => {
      diagram.commandHandler.zoomToFit();
    });
    document.getElementById('remove-condition')?.addEventListener('click', () => {
      const deleteDialog = this.modalService.open(DeleteDialogComponent);
      deleteDialog.componentInstance.recordName = "conditions";
      deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
        if (result) {
          let myData = [];
          myData.push(
            {
              'scenarioId': this.selectedScenarioId,
              'id': 0,
              'key': 1,
            },
          );
          this.globalService.delete<ConditionResult>(this.selectedScenarioId, controllerName + '/DeleteCondition/').subscribe(() => {
            this.success();
            diagram.clear();
          }, error => {
            this.error();
          });
        }
      });
    });

    document.getElementById('center-root')?.addEventListener('click', function () {
      diagram.scale = 1;
      diagram.commandHandler.scrollToPart(diagram.findNodeForKey(1) as Part);
    });
    document.getElementById('save-button')?.addEventListener('click', () => {
      let nodeDataArray = diagram.model.nodeDataArray;
      this.saveData(nodeDataArray);

    });

    function textStyle() {
      return {font: "9pt Segoe UI,sans-serif", stroke: "#67595E"};
    }

  }


  saveData(data: any) {
    this.globalService.save<ConditionResult>(data, controllerName).subscribe(() => {
      this.success();
    }, error => {
      this.error();
    });
  }


  insertCondition() {
    this.changeError();
    let myData = [];
    let nodeDataArray = this.model.nodeDataArray;
    let linkConditionDataArray = [];
    if (nodeDataArray.length == 0) {
      myData.push(
        {
          'scenarioId': this.selectedScenarioId,
          'id': 0,
          'key': 1,
        },
      );
      this.saveData(myData);
    } else if (this.checkDiagram(nodeDataArray)) {
      for (let i = 0; i < nodeDataArray.length; i++) {

        let con = nodeDataArray[i];
        myData.push(
          {
            'key': con.key,
            'scenarioId': this.selectedScenarioId,
            'description': con.description,
            'parent': con.parentId !== null && nodeDataArray.length > 1 ? con.parentId : 0,
            'operator': con.operator,
            'keyCell': con.keyCell,
            'keyValue': con.keyValue,
            'ignoreCase': con.ignoreCase,
            'isInclusive': con.isInclusive,
            'id': 0
          },
        );
        if (nodeDataArray.length > 1) {
          if (con.parentId !== null)
            linkConditionDataArray.push({'from': con.parentId, 'to': con.key});
        }

      }
      this.saveData(myData);
    }
  }
  changeError() {
    this.isError = false;
  }

  public items: BreadCrumbItem[] = [...defaultItems];
  simulatorState = SimulatorState.Condition;

  public onItemClick(item: any): void {
    const index = this.items.findIndex((i) => i.text === item.text);
    let url = this.items
      .slice(0, index + 1)
      .map((i) => i.text?.toLowerCase());

    if (index === 1) {
      url[index] = this.selectedModuleId.toString()
    }
    if (index === 2) {
      url = ['modules/' + this.selectedModuleId + '/apis/' + this.selectedApiId]
    }
    this.router.navigate(url);
  }

  checkRoot(nodeDataArray: Array<ObjectData>) {
    let rootHasChildren = false;
    let root = nodeDataArray.find((x) => x.parentId === null) as Condition;

    for (let i = 0; i < nodeDataArray.length; i++) {
      if (root != undefined) {
        {
          if (nodeDataArray[i].key != root.key) {
            if (nodeDataArray[i].parentId === root.key) {
              rootHasChildren = true;
            }
          }
        }
        // if (nodeDataArray[i].parentId === null || nodeDataArray[i].parentId === undefined)
        //   ++rootNumber
      }
    }
    return rootHasChildren;
    // return rootNumber > 1 || rootHasChildren;
  }

  private checkDiagram(nodeDataArray: Array<ObjectData>) {
    let hasEmptyNode = nodeDataArray
      .filter((x) => x.parentId === null && x.ID === null && x.operator === null && x.keyCell === null);
    if (hasEmptyNode.length != 0) {
      this.showError("Error: You can't save diagram with empty node!")
      return false;
    }
    if (nodeDataArray.length === 0) return false;
    if (nodeDataArray.length === 1) {
      if (nodeDataArray[0].keyCell !== null && nodeDataArray[0].operator === null) {
        return true;
      }
      if (nodeDataArray[0].parentId === undefined && nodeDataArray[0].keyCell === undefined && nodeDataArray[0].operator === undefined) {
        this.showError("Error: You can't save an empty node!")
        return false;
      } else {
        this.checkEmptyNode(nodeDataArray[0] as Condition);
        this.showError("Error: single node must be a statement!")
        return false;
      }
    }
    // let roots = nodeDataArray.filter((x) => x.parentId === null) as Condition[];
    // let roots = nodeDataArray.filter((x) => x.parentId === undefined) as Condition[];
    // if (roots.length > 1) {
    //   this.showError("Error: There is another root in the diagram !");
    //   return false;
    // }
    // if (roots.length === 0) {
    //   this.showError("Error: There isn't any root in the diagram !");
    //   return false;
    // }
    // if (this.checkRoot(nodeDataArray)) {
    if (nodeDataArray.length === 2) {
      this.showError("Error: you must have 1 statement or more than 2 nodes!")
      return false;
    } else {
      let rootNode = nodeDataArray.find((c) => c.parentId == null) as Condition;
      let r = nodeDataArray.filter((c) => c.parentId != null) as Condition[];
      if (rootNode.operator === null) {
        this.showError("Error: every parents must be a brace (operator)!")
        return false;
      }
      for (let i = 0; i < r.length; i++) {
        let g = nodeDataArray.find((c) => c.key == r[i].parentId);
        if (g == null) {
          this.showError("Error: there are some nodes that haven't any parent !")
          return false;
        }
      }
      return this.checkRootChildren(nodeDataArray, rootNode);
    }

    // } else {
    //   this.showError("Error: There is empty node(root) in the diagram !");
    //   return false;
    // }
  }

  checkRootChildren(nodeDataArray: Array<ObjectData>, root: Condition): boolean {
    let childrenNodes = nodeDataArray.filter((c) => c.parentId == root.key) as Condition[];
    for (let i = 0; i < childrenNodes.length; i++) {
      let isStatement = childrenNodes[i].keyCell != null;
      let otherSteps = nodeDataArray.filter((c) => c.parentId == childrenNodes[i].key) as Condition[];
      if (isStatement) // is statement
      {
        if (otherSteps.length != 0) {
          this.showError("Error: parent must be a brace (operator)!");
          return false;
        }
      } // end of statement
      else // is braces
      {
        if (otherSteps.length === 0) {
          this.showError("Error: every braces must have statements!");
          return false;
        } else {
          let checkOtherSteps = otherSteps.filter((x) => x.operator != null) as Condition[];
          if (otherSteps.length === 1) {
            this.showError("Error: every braces must have 2 statements!");
            return false;
          }
          if (checkOtherSteps.length != 0) {
            return this.checkRootChildren(nodeDataArray, childrenNodes[i]);
          } else {
            return true;
          }
        }
      }// end of braces
    }
    return true;
  }

  private checkEmptyNode(node: Condition) {
    if (node.id === null) {
      this.showError("Error: couldn't add an empty node!")
    }
  }


  success() {
    jQuery(".notify").toggleClass("active");
    jQuery("#notifyType").toggleClass("success");
    setTimeout(function () {
      jQuery(".notify").removeClass("active");
      jQuery("#notifyType").removeClass("success");
    }, 3000);
  };

  error() {
    jQuery(".notify").addClass("active");
    jQuery("#notifyType").addClass("failure");

    setTimeout(function () {
      jQuery(".notify").removeClass("active");
      jQuery("#notifyType").removeClass("failure");
    }, 3000);
  };

  private showError(message: string) {
    this.isError = true;
    this.errorMessage = message;
  }
}
