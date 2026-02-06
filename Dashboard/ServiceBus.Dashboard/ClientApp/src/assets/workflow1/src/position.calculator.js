var positionCalculator = function (x = 50, y = 50) {

    let lineSize = 100;
    //let latestPosition = { x: x, y: y };
    let generatedShapes = [];

    function pushShape(size, position, shapeType, key, margin, axis) {
        let obj = { size, position, shapeType, key, margin, axis };
        generatedShapes.push(obj);
        return obj;
    }

    pushShape({ width: 0, height: 0 }, { x: 50, y: -1 * (lineSize / 2) }, 'empty', '-1', 0, '');

    function getShapeScaleAndPosition(shapeType, key, axis) {

        //let oldPosition = latestPosition;
        let marginShpeAxis = 0;
        let scale = { width: 0, height: 0 };


        if (shapeType == 'Icon') {
            scale = { width: 80, height: 80 };
            marginShpeAxis = 400;
        }
        else if (shapeType == 'ModuleApi') {
            scale = { width: 500, height: 310 };
            marginShpeAxis = 0;
        }
        else if (shapeType == 'ModuleApiProps') {
            scale = { width: 550, height: 250 };
            marginShpeAxis = 0;
        }
        else if (shapeType == 'Standard') {
            scale = { width: 500, height: 165 };
            marginShpeAxis = 200;
        }
        else if (shapeType == 'SelfCallEsb') {
            scale = { width: 500, height: 165 };
            marginShpeAxis = 200;
        }
        else if (shapeType == 'AutoServicePropMapping') {
            scale = { width: 900, height: 250 };
            marginShpeAxis = 0;
        }
        else if (shapeType == 'AutoServiceDataMapping') {
            scale = { width: 350, height: 200 };
            marginShpeAxis = 275;
        }
        else if (shapeType == 'Decision') {
            scale = { width: 400, height: 200 };
            marginShpeAxis = 250;
        }

        // latestPosition = {
        //     x: oldPosition.x + marginShpeAxis,
        //     y: oldPosition.y + scale.height + lineSize
        // };

        let filterArr = generatedShapes.filter(m => m.axis != 'x');
        let latestShape = filterArr[filterArr.length - 1];
        
        let pos = {};
        if (axis == 'x') {
            pos = {
                x: latestShape.position.x + lineSize + latestShape.size.width,
                y: (latestShape.position.y + marginShpeAxis) - latestShape.margin
            }
        }
        else if (axis == 'y') {
            pos = {
                x: (latestShape.position.x + marginShpeAxis) - latestShape.margin,
                y: latestShape.position.y + lineSize + latestShape.size.height
            }
        }
        else {
            pos = {
                x: latestShape.position.x + lineSize,
                y: latestShape.position.y + lineSize
            }
        }

        return pushShape(scale, pos, shapeType, key, marginShpeAxis, axis);
    }

    return {
        getShapeScaleAndPosition
    }
}