var customShapeGenerator = function () {
    let pc = new positionCalculator(50, 50);

    function getStepStandardHeaderElement(args) {
        let object = {
            tagName: 'div',
            className: 'w-tag-container',
            children: []
        }

        if (args.isActive != undefined)
            object.children.push({
                tagName: 'span',
                className: (args.isActive ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                textContent: 'فعال'
            });

        if (args.stepRunningKind != undefined)
            object.children.push({
                tagName: 'span',
                className: (args.stepRunningKind ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                textContent: 'sync'
            });

        if (args.stepAttachPath != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: ('url:' + args.stepAttachPath)
            });

        if (args.stepRequestTimeout != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: ('Timeout:' + (args.stepRequestTimeout ? `${args.stepRequestTimeout}ms` : '-'))
            });

        if (args.stepEndpointAddressId != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: (args.stepEndpointAddressId)
            });

        if (args.step != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: ('index:' + args.step)
            });

        if (args.stepZone != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: (args.stepZone)
            });

        if (args.usingVersion != undefined)
            object.children.push({
                tagName: 'span',
                className: 'w-tag',
                textContent: ('v:' + args.usingVersion)
            });

        return object;
    }

    function getDecisionElement(args) {
        //args.text
        const { dia, shapes } = joint;
        const fontAttributes = {
            fontFamily: 'sans-serif',
            fontSize: 15,
            fill: '#000',
        };

        const startColor = '#ff9580';
        const flowColor = '#48cba4';
        const stepColor = '#4a7bcb';
        const decisionColor = '#f7d249';
        let shapeScale = pc.getShapeScaleAndPosition('Decision', '', 'y');

        let conditionElement = new shapes.standard.Path({
            position: shapeScale.position,
            size: shapeScale.size,//{ width: 200, height: 170 },
            z: 1,
            attrs: {
                body: {
                    d: 'M 0 calc(0.5 * h) calc(0.5 * w) 0 calc(w) calc(0.5 * h) calc(0.5 * w) calc(h) Z',
                    fill: decisionColor,
                    stroke: 'none'
                },
                label: {
                    ...fontAttributes,
                    text: args.text
                }
            }
        });

        return conditionElement;
    }

    function getModuleApiElement(args) {
        //args.operationId
        //args.name
        //args.path
        //args.methodType
        //args.zone
        //args.requestTimeout
        //args.soapAction
        //args.validateRequestByInputType
        //args.executeMode
        //args.skipFailedReverse
        //args.isIgnoreCookie
        //args.isEnabled
        //args.description
        //args.sendAckBeforeProcessUI
        //args.runningStrategy
        //args.enableCaching
        //args.isCircuitBreakerActive
        //args.irreversibleMediator

        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('ModuleApi', '', 'y');

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: args.name,
                description: args.desc,
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                className: 'html-element',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box'
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [{
                    tagName: 'label',
                    className: 'html-element-header',
                    groupSelector: 'field',
                    attributes: {
                        'data-attribute': 'header'
                    }
                }, {
                    tagName: 'p',
                    textContent: args.description
                }, {
                    tagName: 'div',
                    className: 'w-address-container',
                    event: 'element:delete',
                    children: [
                        {
                            tagName: 'span',
                            className: 'w-http-method',
                            textContent: `${args.methodType}`
                        },
                        {
                            tagName: 'span',
                            className: 'w-http-address',
                            textContent: `${args.path}`,
                        }
                    ]
                },
                {
                    tagName: 'div',
                    className: 'w-tag-container',
                    children: [{
                        tagName: 'span',
                        className: (args.executeMode ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                        textContent: 'گام ها'
                    }, {
                        tagName: 'span',
                        className: (args.skipFailedReverse ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                        textContent: 'برگشت تراکنش بدون اولویت'
                    }, {
                        tagName: 'span',
                        className: (args.isEnabled ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                        textContent: 'فعال'
                    }, {
                        tagName: 'span',
                        className: (args.validateRequestByInputType ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                        textContent: 'اعتبارسنجی درخواست'
                    }, {
                        tagName: 'span',
                        className: (args.isIgnoreCookie ? 'w-tag w-tag-enable' : 'w-tag w-tag-disable'),
                        textContent: 'ارسال کوکی'
                    }]
                }, {
                    tagName: 'div',
                    className: 'w-tag-container',
                    children: [{
                        tagName: 'span',
                        className: (args.runningStrategy ? 'w-tag-info w-tag-info-enable' : 'w-tag-info w-tag-info-disable'),
                        textContent: 'درخواست گروهی',
                        attributes: {
                            'data-event-attr': 'batch'
                        }
                    }, {
                        tagName: 'span',
                        className: (args.enableCaching ? 'w-tag-info w-tag-info-enable' : 'w-tag-info w-tag-info-disable'),
                        textContent: 'کشینگ سرویس',
                        attributes: {
                            'data-event-attr': 'cache'
                        }
                    }, {
                        tagName: 'span',
                        className: (args.isIgnoreCookie ? 'w-tag-info w-tag-info-enable' : 'w-tag-info w-tag-info-disable'),
                        textContent: 'isCircuitBreakerActive',
                        attributes: {
                            'data-event-attr': 'CircuitBreaker'
                        }
                    }]
                },]
            }]
        });

        // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
        joint.shapes.html.ElementView = ElementView.extend({

            html: null,

            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    function getModuleApiPropsElement(args) {
        //args.props

        let propElements = [];
        args.props.forEach((current, index, arr) => {
            propElements.push({
                tagName: 'span',
                className: 'w-prop',
                textContent: `@(${current.name})`
            });
        });

        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('ModuleApiProps', '', 'x');

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: 'متغیر ها',
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                className: 'html-element',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box',
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [{
                    tagName: 'label',
                    className: 'html-element-header',
                    groupSelector: 'field',
                    attributes: {
                        'data-attribute': 'header'
                    }
                }, {
                    tagName: 'div',
                    className: 'w-props-container',
                    children: propElements
                }]
            }]
        });

        // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
        joint.shapes.html.ElementView = ElementView.extend({

            html: null,

            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    function getModuleApiStepStandardElement(args) {
        //args.stepAttachPath
        //args.stepName
        //args.mediatorStepKind
        //args.stepZone
        //args.stepRequestTimeout
        //args.stepEndpointAddressId
        //args.stepRunningKind
        //args.usingVersion
        //args.sendAckBeforeProcessUI
        //args.stepSkipProviderErrors
        //args.persistEndpointReq
        //args.isActive
        //args.isIgnoreCookie
        //args.stepReversible
        //args.useSimulator
        //args.
        //args.
        //args.

        let hElements = getStepStandardHeaderElement(args);
        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('Standard', '', 'y');

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: args.stepName + ` [${args.mediatorStepKind}]`,
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                className: 'html-element',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box'
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [{
                    tagName: 'label',
                    className: 'html-element-header',
                    groupSelector: 'field',
                    attributes: {
                        'data-attribute': 'header'
                    }
                }, hElements]
            }]
        });

        // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
        joint.shapes.html.ElementView = ElementView.extend({

            html: null,

            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    function getModuleApiStepPropMappingElement(args) {
        //args.propMappings
        //args.stepName

        let propMappingElements = [];
        args.propMappings.forEach((current, index, arr) => {
            propMappingElements.push({
                tagName: 'div',
                className: 'w-prop-mapping',
                children: [
                    {
                        tagName: 'div',
                        textContent: `@(${current.propName}) ---> [${current.valuePlace}${(current.contentType ? ` (${current.contentType})` : '')}]`
                    },
                    {
                        tagName: 'ul',
                        className: 'w-list',
                        children: current.propValuePaths.split(',').map((v) => { return { tagName: 'li', textContent: v } })
                        // [
                        //     { tagName: 'li', textContent: 'RsCode' },
                        //     { tagName: 'li', textContent: 'Message' },
                        //     { tagName: 'li', textContent: '@msg(rscode)' }
                        // ]
                    }
                ]
            });
        });

        let hElements = getStepStandardHeaderElement(args);
        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('AutoServicePropMapping', '', 'y');

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: args.stepName,
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                className: 'html-element',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box'
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [{
                    tagName: 'label',
                    className: 'html-element-header',
                    groupSelector: 'field',
                    attributes: {
                        'data-attribute': 'header'
                    }
                }, hElements,
                {
                    tagName: 'div',
                    className: 'w-prop-mapping-container',
                    children: propMappingElements
                }]
            }]
        });

        // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
        joint.shapes.html.ElementView = ElementView.extend({

            html: null,

            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    function getModuleApiStepDataMappingElement(args) {
        //args.stepName
        //args.dataMapping
        //args.dataMapping.content
        //args.dataMapping.contentArray
        //args.dataMapping.contentType
        //args.dataMapping.headers
        //args.dataMapping.httpStatusCode
        //args.dataMapping.mappingArea

        let hElements = getStepStandardHeaderElement(args);
        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('AutoServiceDataMapping', '', 'y');

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: args.stepName,
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                className: 'html-element',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box'
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [{
                    tagName: 'label',
                    className: 'html-element-header',
                    groupSelector: 'field',
                    attributes: {
                        'data-attribute': 'header'
                    }
                }, hElements, {
                    tagName: 'div',
                    className: 'w-data-mapping-container col text-center',
                    children: [
                        {
                            tagName: 'button',
                            className: 'btn btn-info',
                            attributes: {
                                'data-event-attr-title': `${args.dataMapping.contentType} [${args.dataMapping.httpStatusCode}]`,
                                'data-event-attr': args.dataMapping.content
                            },
                            children: [
                                {
                                    tagName: 'i',
                                    className: (args.icon ? args.icon : 'bi bi-box'),
                                    style: {
                                        'font-size': '54px',
                                    },
                                    attributes: {
                                        'data-event-attr-title': `${args.dataMapping.contentType} [${args.dataMapping.httpStatusCode}]`,
                                        'data-event-attr': args.dataMapping.content
                                    },
                                }
                            ]
                        }
                    ]
                }]
            }]
        });

        // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
        joint.shapes.html.ElementView = ElementView.extend({
            html: null,
            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    function getIconElement(args) {

        //args.icon
        //args.axis
        //title
        //content

        let Element = joint.dia.Element;
        let ElementView = joint.dia.ElementView;
        let shapeScale = pc.getShapeScaleAndPosition('Icon', args.id, args.axis);

        Element.define('html.Element', {
            size: shapeScale.size,
            fields: {
                header: args.stepName,
                name: '',
                resource: '',
                state: ''
            },
            attrs: {
                placeholder: {
                    width: 'calc(w)',
                    height: 'calc(h)',
                    fill: 'transparent',
                    stroke: '#D4D4D4'
                }
            }
        }, {
            markup: [{
                tagName: 'rect',
                selector: 'placeholder'
            }],
            htmlMarkup: [{
                tagName: 'div',
                selector: 'htmlRoot',
                groupSelector: 'field',
                style: {
                    'position': 'absolute',
                    'pointer-events': 'auto',
                    'user-select': 'none',
                    'box-sizing': 'border-box'
                },
                attributes: {
                    'data-attribute': 'state'
                },
                children: [
                    {
                        tagName: 'button',
                        className: 'btn btn-info',
                        attributes: {
                            'data-event-attr-title': args.title,
                            'data-event-attr': args.content
                        },
                        children: [
                            {
                                tagName: 'i',
                                className: (args.icon ? args.icon : 'bi bi-card-text'),
                                style: {
                                    'font-size': '54px',
                                },
                                attributes: {
                                    'data-event-attr-title': args.title,
                                    'data-event-attr': args.content
                                },
                            }
                        ]
                    }
                ]
            }]
        });

        joint.shapes.html.ElementView = ElementView.extend({
            html: null,
            presentationAttributes: ElementView.addPresentationAttributes({
                position: ['HTML_UPDATE'],
                size: ['HTML_UPDATE'],
                fields: ['HTML_FIELD_UPDATE'],
                z: ['HTML_Z_INDEX']
            }),

            // Run these upon first render
            initFlag: ElementView.prototype.initFlag.concat([
                'HTML_UPDATE',
                'HTML_FIELD_UPDATE',
                'HTML_Z_INDEX'
            ]),

            confirmUpdate: function () {
                let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                if (this.hasFlag(flags, 'HTML_UPDATE')) {
                    this.updateHTML();
                    flags = this.removeFlag(flags, 'HTML_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                    this.updateFields();
                    flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                }
                if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                    this.updateZIndex();
                    flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                }
                return flags;
            },

            onRender: function () {
                this.removeHTMLMarkup();
                this.renderHTMLMarkup();
                return this;
            },

            renderHTMLMarkup: function () {
                let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                let html = doc.selectors.htmlRoot;
                let fields = doc.groupSelectors.field;
                // React on all box changes. e.g. input change
                html.addEventListener('change', this.onFieldChange.bind(this), false);
                this.paper.htmlContainer.appendChild(doc.fragment);
                this.html = html;
                this.fields = fields;
                html.setAttribute('model-id', this.model.id);
            },

            removeHTMLMarkup: function () {
                let html = this.html;
                if (!html) return;
                this.paper.htmlContainer.removeChild(html);
                this.html = null;
                this.fields = null;
            },

            updateHTML: function () {
                let bbox = this.model.getBBox();
                let html = this.html;
                html.style.width = bbox.width + 'px';
                html.style.height = bbox.height + 'px';
                html.style.left = bbox.x + 'px';
                html.style.top = bbox.y + 'px';
            },

            onFieldChange: function (evt) {
                let input = evt.target;
                let attribute = input.dataset.attribute;
                if (attribute) {
                    this.model.prop(['fields', attribute], input.value);
                }
            },

            updateFields: function () {
                this.fields.forEach(function (field) {
                    let attribute = field.dataset.attribute;
                    let value = this.model.prop(['fields', attribute]);
                    switch (field.tagName.toUpperCase()) {
                        case 'LABEL':
                            field.textContent = value;
                            break;
                        case 'INPUT':
                        case 'SELECT':
                            field.value = value;
                            if (value) {
                                field.classList.remove('field-empty');
                            } else {
                                field.classList.add('field-empty');
                            }
                            break;
                        case 'DIV':
                            field.dataset[attribute] = value;
                            break;
                    }
                }.bind(this));
            },

            updateZIndex: function () {
                this.html.style.zIndex = this.model.get('z') || 0;
            },

            onRemove: function () {
                this.removeHTMLMarkup();
            }
        });

        return new joint.shapes.html.Element({
            position: shapeScale.position,
            fields: {
                name: 'Measure',
                resource: 'mamad',
                state: 'at-risk'
            }
        });
    }

    return {
        getDecisionElement,
        getModuleApiElement,
        getModuleApiPropsElement,
        getModuleApiStepStandardElement,
        getModuleApiStepPropMappingElement,
        getModuleApiStepDataMappingElement,
        getIconElement,


        getTaskElement: function (text, x, y) {
            let Element = joint.dia.Element;
            let ElementView = joint.dia.ElementView;

            Element.define('html.Element', {
                size: { width: 250, height: 230 },
                fields: {
                    header: text,
                    name: '',
                    resource: '',
                    state: ''
                },
                attrs: {
                    placeholder: {
                        width: 'calc(w)',
                        height: 'calc(h)',
                        fill: 'transparent',
                        stroke: '#D4D4D4'
                    }
                }
            }, {
                markup: [{
                    tagName: 'rect',
                    selector: 'placeholder'
                }],
                htmlMarkup: [{
                    tagName: 'div',
                    className: 'html-element',
                    selector: 'htmlRoot',
                    groupSelector: 'field',
                    style: {
                        'position': 'absolute',
                        'pointer-events': 'auto',
                        'user-select': 'none',
                        'box-sizing': 'border-box'
                    },
                    attributes: {
                        'data-attribute': 'state'
                    },
                    children: [{
                        tagName: 'label',
                        className: 'html-element-header',
                        groupSelector: 'field',
                        attributes: {
                            'data-attribute': 'header'
                        }
                    }, {
                        tagName: 'label',
                        className: 'html-element-label',
                        textContent: 'Name',
                        children: [{
                            tagName: 'input',
                            className: 'html-element-field',
                            groupSelector: 'field',
                            attributes: {
                                'data-attribute': 'name',
                                'placeholder': 'Name'
                            },
                            style: {
                                'pointer-events': 'auto'
                            }
                        }]
                    }, {
                        tagName: 'label',
                        className: 'html-element-label',
                        textContent: 'Resource',
                        children: [{
                            tagName: 'select',
                            className: 'html-element-field',
                            groupSelector: 'field',
                            attributes: {
                                'data-attribute': 'resource'
                            },
                            style: {
                                'pointer-events': 'auto'
                            },
                            children: [{
                                tagName: 'option',
                                textContent: 'Resource',
                                attributes: {
                                    'value': '',
                                    'disabled': 'true'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'Mamad',
                                attributes: {
                                    'value': 'mamad'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'Naser',
                                attributes: {
                                    'value': 'naser'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'Gholam',
                                attributes: {
                                    'value': 'gholam'
                                }
                            }]
                        }]
                    }]
                }]
            });

            // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
            joint.shapes.html.ElementView = ElementView.extend({

                html: null,

                presentationAttributes: ElementView.addPresentationAttributes({
                    position: ['HTML_UPDATE'],
                    size: ['HTML_UPDATE'],
                    fields: ['HTML_FIELD_UPDATE'],
                    z: ['HTML_Z_INDEX']
                }),

                // Run these upon first render
                initFlag: ElementView.prototype.initFlag.concat([
                    'HTML_UPDATE',
                    'HTML_FIELD_UPDATE',
                    'HTML_Z_INDEX'
                ]),

                confirmUpdate: function () {
                    let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                    if (this.hasFlag(flags, 'HTML_UPDATE')) {
                        this.updateHTML();
                        flags = this.removeFlag(flags, 'HTML_UPDATE');
                    }
                    if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                        this.updateFields();
                        flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                    }
                    if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                        this.updateZIndex();
                        flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                    }
                    return flags;
                },

                onRender: function () {
                    this.removeHTMLMarkup();
                    this.renderHTMLMarkup();
                    return this;
                },

                renderHTMLMarkup: function () {
                    let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                    let html = doc.selectors.htmlRoot;
                    let fields = doc.groupSelectors.field;
                    // React on all box changes. e.g. input change
                    html.addEventListener('change', this.onFieldChange.bind(this), false);
                    this.paper.htmlContainer.appendChild(doc.fragment);
                    this.html = html;
                    this.fields = fields;
                    html.setAttribute('model-id', this.model.id);
                },

                removeHTMLMarkup: function () {
                    let html = this.html;
                    if (!html) return;
                    this.paper.htmlContainer.removeChild(html);
                    this.html = null;
                    this.fields = null;
                },

                updateHTML: function () {
                    let bbox = this.model.getBBox();
                    let html = this.html;
                    html.style.width = bbox.width + 'px';
                    html.style.height = bbox.height + 'px';
                    html.style.left = bbox.x + 'px';
                    html.style.top = bbox.y + 'px';
                },

                onFieldChange: function (evt) {
                    let input = evt.target;
                    let attribute = input.dataset.attribute;
                    if (attribute) {
                        this.model.prop(['fields', attribute], input.value);
                    }
                },

                updateFields: function () {
                    this.fields.forEach(function (field) {
                        let attribute = field.dataset.attribute;
                        let value = this.model.prop(['fields', attribute]);
                        switch (field.tagName.toUpperCase()) {
                            case 'LABEL':
                                field.textContent = value;
                                break;
                            case 'INPUT':
                            case 'SELECT':
                                field.value = value;
                                if (value) {
                                    field.classList.remove('field-empty');
                                } else {
                                    field.classList.add('field-empty');
                                }
                                break;
                            case 'DIV':
                                field.dataset[attribute] = value;
                                break;
                        }
                    }.bind(this));
                },

                updateZIndex: function () {
                    this.html.style.zIndex = this.model.get('z') || 0;
                },

                onRemove: function () {
                    this.removeHTMLMarkup();
                }
            });

            return new joint.shapes.html.Element({
                position: { x: x, y: y },
                fields: {
                    name: 'Measure',
                    resource: 'mamad',
                    state: 'at-risk'
                }
            });
        },

        getDefaultTaskElement: function () {
            let Element = joint.dia.Element;
            let ElementView = joint.dia.ElementView;

            Element.define('html.Element', {
                size: { width: 250, height: 228 },
                fields: {
                    header: 'Task',
                    name: '',
                    resource: '',
                    state: ''
                },
                attrs: {
                    placeholder: {
                        width: 'calc(w)',
                        height: 'calc(h)',
                        fill: 'transparent',
                        stroke: '#D4D4D4'
                    }
                }
            }, {
                markup: [{
                    tagName: 'rect',
                    selector: 'placeholder'
                }],
                htmlMarkup: [{
                    tagName: 'div',
                    className: 'html-element',
                    selector: 'htmlRoot',
                    groupSelector: 'field',
                    style: {
                        'position': 'absolute',
                        'pointer-events': 'auto',
                        'user-select': 'none',
                        'box-sizing': 'border-box'
                    },
                    attributes: {
                        'data-attribute': 'state'
                    },
                    children: [{
                        tagName: 'label',
                        className: 'html-element-header',
                        groupSelector: 'field',
                        attributes: {
                            'data-attribute': 'header'
                        }
                    }, {
                        tagName: 'label',
                        className: 'html-element-label',
                        textContent: 'Name',
                        children: [{
                            tagName: 'input',
                            className: 'html-element-field',
                            groupSelector: 'field',
                            attributes: {
                                'data-attribute': 'name',
                                'placeholder': 'Name'
                            },
                            style: {
                                'pointer-events': 'auto'
                            }
                        }]
                    }, {
                        tagName: 'label',
                        className: 'html-element-label',
                        textContent: 'Resource',
                        children: [{
                            tagName: 'select',
                            className: 'html-element-field',
                            groupSelector: 'field',
                            attributes: {
                                'data-attribute': 'resource'
                            },
                            style: {
                                'pointer-events': 'auto'
                            },
                            children: [{
                                tagName: 'option',
                                textContent: 'Resource',
                                attributes: {
                                    'value': '',
                                    'disabled': 'true'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'John',
                                attributes: {
                                    'value': 'john'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'Mary',
                                attributes: {
                                    'value': 'mary'
                                }
                            }, {
                                tagName: 'option',
                                textContent: 'Bob',
                                attributes: {
                                    'value': 'bob'
                                }
                            }]
                        }]
                    }]
                }]
            });

            // Custom view for JointJS HTML element that displays an HTML <div></div> above the SVG Element.
            joint.shapes.html.ElementView = ElementView.extend({

                html: null,

                presentationAttributes: ElementView.addPresentationAttributes({
                    position: ['HTML_UPDATE'],
                    size: ['HTML_UPDATE'],
                    fields: ['HTML_FIELD_UPDATE'],
                    z: ['HTML_Z_INDEX']
                }),

                // Run these upon first render
                initFlag: ElementView.prototype.initFlag.concat([
                    'HTML_UPDATE',
                    'HTML_FIELD_UPDATE',
                    'HTML_Z_INDEX'
                ]),

                confirmUpdate: function () {
                    let flags = ElementView.prototype.confirmUpdate.apply(this, arguments);
                    if (this.hasFlag(flags, 'HTML_UPDATE')) {
                        this.updateHTML();
                        flags = this.removeFlag(flags, 'HTML_UPDATE');
                    }
                    if (this.hasFlag(flags, 'HTML_FIELD_UPDATE')) {
                        this.updateFields();
                        flags = this.removeFlag(flags, 'HTML_FIELD_UPDATE');
                    }
                    if (this.hasFlag(flags, 'HTML_Z_INDEX')) {
                        this.updateZIndex();
                        flags = this.removeFlag(flags, 'HTML_Z_INDEX');
                    }
                    return flags;
                },

                onRender: function () {
                    this.removeHTMLMarkup();
                    this.renderHTMLMarkup();
                    return this;
                },

                renderHTMLMarkup: function () {
                    let doc = joint.util.parseDOMJSON(this.model.htmlMarkup, V.namespace.xhtml);
                    let html = doc.selectors.htmlRoot;
                    let fields = doc.groupSelectors.field;
                    // React on all box changes. e.g. input change
                    html.addEventListener('change', this.onFieldChange.bind(this), false);
                    this.paper.htmlContainer.appendChild(doc.fragment);
                    this.html = html;
                    this.fields = fields;
                    html.setAttribute('model-id', this.model.id);
                },

                removeHTMLMarkup: function () {
                    let html = this.html;
                    if (!html) return;
                    this.paper.htmlContainer.removeChild(html);
                    this.html = null;
                    this.fields = null;
                },

                updateHTML: function () {
                    let bbox = this.model.getBBox();
                    let html = this.html;
                    html.style.width = bbox.width + 'px';
                    html.style.height = bbox.height + 'px';
                    html.style.left = bbox.x + 'px';
                    html.style.top = bbox.y + 'px';
                },

                onFieldChange: function (evt) {
                    let input = evt.target;
                    let attribute = input.dataset.attribute;
                    if (attribute) {
                        this.model.prop(['fields', attribute], input.value);
                    }
                },

                updateFields: function () {
                    this.fields.forEach(function (field) {
                        let attribute = field.dataset.attribute;
                        let value = this.model.prop(['fields', attribute]);
                        switch (field.tagName.toUpperCase()) {
                            case 'LABEL':
                                field.textContent = value;
                                break;
                            case 'INPUT':
                            case 'SELECT':
                                field.value = value;
                                if (value) {
                                    field.classList.remove('field-empty');
                                } else {
                                    field.classList.add('field-empty');
                                }
                                break;
                            case 'DIV':
                                field.dataset[attribute] = value;
                                break;
                        }
                    }.bind(this));
                },

                updateZIndex: function () {
                    this.html.style.zIndex = this.model.get('z') || 0;
                },

                onRemove: function () {
                    this.removeHTMLMarkup();
                }
            });

            return new joint.shapes.html.Element({
                position: { x: 298, y: 150 },
                fields: {
                    name: 'Promote',
                    resource: 'mary'
                }
            });
        },
    }
}
