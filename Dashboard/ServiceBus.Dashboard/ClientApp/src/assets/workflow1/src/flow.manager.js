var flowManager = function () {
    const { dia, shapes } = joint;
    const svg = joint.util.svg;
    var graph = new joint.dia.Graph;
    var paper;

    const fontAttributes = {
        fontFamily: 'sans-serif',
        fontSize: 15,
        fill: '#fff',
    };

    const startColor = '#ff9580';
    const flowColor = '#48cba4';
    const stepColor = '#4a7bcb';
    const decisionColor = '#80aaff';

    let _xMarginLink = 300;

    let _shapes = [];
    let _shapeMapsWithMeta = [];

    function initPaper() {
        paper = new joint.dia.Paper({
            el: document.getElementById('paper'),
            width: "100%",
            height: "100%",
            snapLabels: true,
            interactive: {
                linkMove: false
            },
            defaultConnectionPoint: { name: 'boundary' },
            defaultRouter: {
                name: 'orthogonal', args: { padding: 5 }
            },
            model: graph
        });
        // paper = new dia.Paper({
        //     el: document.getElementById('paper'),
        //     model: graph,
        //     cellViewNamespace: shapes,
        //     width: "100%",
        //     height: "100%",
        //     async: true,
        //     frozen: true,
        //     //sorting: joint.dia.Paper.sorting.NONE,
        //     sorting: dia.Paper.sorting.APPROX,
        //     background: { color: "#F3F7F6" },
        //     snapLabels: true,
        //     interactive: {
        //         linkMove: false
        //     },
        //     defaultConnectionPoint: { name: 'boundary' },
        //     defaultRouter: {
        //         name: 'orthogonal', args: { padding: 5 }
        //     },
        //     guard: function (evt) {
        //         var inputs = ['INPUT', 'SELECT', 'TEXTAREA'];
        //         return inputs.indexOf(evt.target.tagName.toUpperCase()) > -1;
        //     }
        // });

        let htmlContainer = document.createElement('div');
        htmlContainer.style.pointerEvents = 'none';
        htmlContainer.style.position = 'absolute';
        htmlContainer.style.inset = '0';
        paper.el.appendChild(htmlContainer);
        paper.htmlContainer = htmlContainer;

        paper.on('scale translate', function () {
            // Update the transformation of all JointJS HTML Elements
            let htmlContainer = this.htmlContainer;
            htmlContainer.style.transformOrigin = '0 0';
            htmlContainer.style.transform = V.matrixToTransformString(this.matrix());
        });

        paper.on('blank:pointerdown cell:pointerdown', function () {
            document.activeElement.blur();
        });
    }

    function addToShapes(shape, shapeType, customShapeId, fromShapeId) {

        if (!shape)
            return;

        if (_shapes.length == 0) {
            _shapes.push(shape);

        } else {
            let find = _shapes.find(m => m.id == shape.id);
            if (!find) {
                _shapes.push(shape);
            }
        }

        if (customShapeId && fromShapeId) {
            let shapeMapObj = {
                shapeId: shape.id,
                shapeType,
                customShapeId,
                fromShapeId
            };

            if (_shapeMapsWithMeta.length == 0)
                _shapeMapsWithMeta.push(shapeMapObj);

            let findMap = _shapeMapsWithMeta.find(m => m.shapeId == shape.id);
            if (!findMap)
                _shapeMapsWithMeta.push(shapeMapObj);
        }
    }

    function createLink(source, target, linkLabel, vertices) {
        // addToShapes(source);
        // addToShapes(target, meta);

        joint.linkTools.InfoButton = joint.linkTools.Button.extend({
            name: 'info-button',
            options: {
                markup: //svg`<svg xmlns="http://www.w3.org/2000/svg" fill="currentColor" class="bi bi-plus" viewBox="0 0 16 16"> <path d="M8 4a.5.5 0 0 1 .5.5v3h3a.5.5 0 0 1 0 1h-3v3a.5.5 0 0 1-1 0v-3h-3a.5.5 0 0 1 0-1h3v-3A.5.5 0 0 1 8 4z"/> </svg>`,
                    [{
                        tagName: 'circle',
                        selector: 'button',
                        attributes: {
                            'r': 7,
                            'fill': '#001DFF',
                            'cursor': 'pointer'
                        }
                    }, {
                        tagName: 'path',
                        selector: 'icon',
                        attributes: {
                            'd': 'M -2 4 2 4 M 0 3 0 0 M -2 -1 1 -1 M -1 -4 1 -4',
                            'fill': 'none',
                            'stroke': '#FFFFFF',
                            'stroke-width': 2,
                            'pointer-events': 'none'
                        }
                    }],
                distance: 30,
                offset: 0,
                action: function (evt) {
                    alert('View id: ' + this.id + '\n' + 'Model id: ' + this.model.id);
                }
            }
        });

        //var verticesTool = new joint.linkTools.Vertices();
        //var segmentsTool = new joint.linkTools.Segments();
        //var sourceArrowheadTool = new joint.linkTools.SourceArrowhead();
        //var targetArrowheadTool = new joint.linkTools.TargetArrowhead();
        //var sourceAnchorTool = new joint.linkTools.SourceAnchor();
        //var targetAnchorTool = new joint.linkTools.TargetAnchor();
        //var boundaryTool = new joint.linkTools.Boundary();
        var removeButton = new joint.linkTools.Remove({
            distance: 10
        });
        var infoButton = new joint.linkTools.InfoButton();

        var toolsView = new joint.dia.ToolsView({
            tools: [
                // verticesTool, segmentsTool,
                // sourceArrowheadTool, targetArrowheadTool,
                // sourceAnchorTool, targetAnchorTool,
                // boundaryTool,
                //removeButton, infoButton
            ]
        });

        paper.on('link:mouseenter', function (linkView) {
            linkView.addTools(toolsView);
        });

        paper.on('link:mouseleave', function (linkView) {
            linkView.removeTools();
        });

        let _link = new shapes.standard.Link({
            source: { id: source.id },
            target: { id: target.id },
            z: 2,
            attrs: {
                line: {
                    stroke: flowColor
                }
            },
            defaultLabel: {
                attrs: {
                    labelBody: {
                        ref: 'labelText',
                        x: 'calc(x - 8)',
                        y: 'calc(y - 8)',
                        width: 'calc(w + 16)',
                        height: 'calc(h + 16)',
                        fill: flowColor,
                        stroke: 'none',
                        rx: 5,
                        ry: 5
                    },
                    labelText: {
                        ...fontAttributes,
                        textAnchor: 'middle',
                        textVerticalAnchor: 'middle',
                        text: 'sss'
                    }
                },
                markup: [
                    {
                        tagName: 'rect',
                        selector: 'labelBody'
                    }, {
                        tagName: 'text',
                        selector: 'labelText'
                    }
                ],
            }
        });

        if (linkLabel)
            _link.labels([{ attrs: { labelText: { text: linkLabel } } }]);

        if (vertices) {
            vertices = [
                { x: (source.attributes.position.x + source.attributes.size.width) + _xMarginLink, y: (source.attributes.size.height / 2) + source.attributes.position.y },
                { x: (target.attributes.position.x + target.attributes.size.width) + _xMarginLink, y: (target.attributes.size.height / 2) + target.attributes.position.y }];

            _link.vertices(vertices);
            _xMarginLink += 40;
        }

        _link.connector('jumpover', { size: 10 });

        addToShapes(_link, 'Link');
    }

    function buildFlow() {
        graph.addCells(_shapes);
        const panZoom = svgPanZoom(paper.svg, {
            viewportSelector: paper.layers,
            zoomEnabled: true,
            panEnabled: false,
            controlIconsEnabled: true,
            maxZoom: 2,
            minZoom: 0.1,
            onUpdatedCTM: (function () {
                let currentMatrix = paper.matrix();
                return function onUpdatedCTM(matrix) {
                    const { a, d, e, f } = matrix;
                    const { a: ca, d: cd, e: ce, f: cf } = currentMatrix;
                    const translateChanged = (e !== ce || f !== cf)
                    if (translateChanged) {
                        paper.trigger('translate', e - ce, f - cf);
                    }
                    const scaleChanged = (a !== ca || d !== cd);
                    if (scaleChanged) {
                        paper.trigger('scale', a, d, e, f);
                    }
                    currentMatrix = matrix;
                }
            })()
        });

        paper.on('blank:pointerdown', function () {
            panZoom.enablePan();
        });

        paper.on('blank:pointerup', function () {
            panZoom.disablePan();
        });

    }

    function findByCustomShapeId(customShapeId) {
        let mainShape = _shapeMapsWithMeta.find(m => m.customShapeId == customShapeId);
        if (mainShape) {
            let fromShape = _shapeMapsWithMeta.find(m => m.shapeId == mainShape.fromShapeId);

            if (fromShape)
                return {
                    mainShapeType: mainShape.shapeType,
                    fromShapeType: fromShape.shapeType,
                    mainShape: _shapes.find(m => m.id == mainShape.shapeId),
                    fromShape: _shapes.find(m => m.id == fromShape.shapeId)
                };
        }

        return null;
    }

    return {
        initPaper,
        addToShapes,
        createLink,
        buildFlow,
        findByCustomShapeId
    }
}