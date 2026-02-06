var CommonTools = new function () {
    let blockList = [];


    return {
        BlockUI: (target) => {
            try {
                let target2 = document.querySelector(target);
                let find = blockList.find(m => m.element == target);
                if (find) {
                    find.blockUI.block();
                }
                else {
                    let blockUI = new KTBlockUI(target2);
                    blockUI.block();
                    blockList.push({ element: target, blockUI: blockUI });
                }
            } catch (e) {

            }
        },

        UnBlockUI: (target) => {
            try {
                let find = blockList.find(m => m.element == target);
                if (find) {
                    find.blockUI.release();
                    find.blockUI.element.classList.remove('blockui');
                    //blockList.splice(blockList.findIndex(m => m.element == target), 1);
                }
            } catch (e) {

            }
        },

        SweetAlert: (title, text, icon, confirmButtonText, cancelButtonText, confirmMethod, cancelMethod) => {

            const swalWithBootstrapButtons = Swal.mixin({
                customClass: {
                    confirmButton: 'btn btn-success',
                    cancelButton: 'btn btn-danger'
                },
                buttonsStyling: false
            })

            swalWithBootstrapButtons.fire({
                title,
                text,
                icon: icon ? icon : 'info',
                showCancelButton: (cancelButtonText ? true : false),
                confirmButtonText: confirmButtonText,
                cancelButtonText: (cancelButtonText ? cancelButtonText : undefined),
                reverseButtons: true
            }).then((result) => {
                if (result.isConfirmed) {
                    if (confirmMethod) {
                        let splitedMethod = confirmMethod.split('#');
                        DotNet.invokeMethodAsync(splitedMethod[0], splitedMethod[1])
                            .then(data => {//console.log(data);
                            });
                    }

                } else if (
                    /* Read more about handling dismissals below */
                    result.dismiss === Swal.DismissReason.cancel
                ) {
                    if (cancelMethod) {
                        let splitedMethod = cancelMethod.split('#');
                        DotNet.invokeMethodAsync(splitedMethod[0], splitedMethod[1])
                            .then(data => {//console.log(data);
                            });
                    }
                    //swalWithBootstrapButtons.fire(
                    //    'Cancelled',
                    //    'Your imaginary file is safe :)',
                    //    'error'
                    //)
                }
            })
        },

        ModalHandle: (modalId, state) => {
            //if (state === 'show') {
            //    let items = $('.modal.show');
            //    if (items.length == 1) {
            //        let oldId = items[0].id;
            //        $(modalId).attr('kt_old_modal', oldId);
            //        $('#' + oldId).modal('hide');   
            //    }
                    
            //}
            //else if (state === 'hide') {
            //    let oldId = $(modalId).attr('kt_old_modal');
            //    $('#' + oldId).modal('show');
            //}

            $(modalId).modal(state); 
        },

        DownloadFileFromStream: async (fileName, contentStreamReference) => {
            const arrayBuffer = await contentStreamReference.arrayBuffer();
            const blob = new Blob([arrayBuffer]);
            const url = URL.createObjectURL(blob);
            const anchorElement = document.createElement('a');
            anchorElement.href = url;
            anchorElement.download = fileName ?? '';
            anchorElement.click();
            anchorElement.remove();
            URL.revokeObjectURL(url);
        },

        TriggerFileDownload: (fileName, url) => {
            const anchorElement = document.createElement('a');
            anchorElement.href = url;
            anchorElement.download = fileName ?? '';
            anchorElement.click();
            anchorElement.remove();
        },

        InsertValueAtCursorByElementId: (elementId, val) => {
            let myField = document.getElementById(elementId);
            let myValue = val;

            //IE support
            if (document.selection) {
                myField.focus();
                sel = document.selection.createRange();
                sel.text = myValue;
            }
            //MOZILLA and others
            else if (myField.selectionStart || myField.selectionStart == '0') {
                var startPos = myField.selectionStart;
                var endPos = myField.selectionEnd;
                myField.value = myField.value.substring(0, startPos)
                    + myValue
                    + myField.value.substring(endPos, myField.value.length);
            } else {
                myField.value += myValue;
            }

            return myField.value;
        },

        ScrolToEnd: (elementId) => {
            try {
                let objDiv = document.getElementById(elementId);
                objDiv.scrollTop = objDiv.scrollHeight;
            } catch (e) {

            }
            
        }
    }

}