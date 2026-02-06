export function BlockUI(trget) {
    $(document).ready(function () {
        let target2 = document.querySelector(trget);
        let blockUI = new KTBlockUI(target2);
        blockUI.block();
    });
}

export function UnBlockUI(trget) {
    $(document).ready(function () {
        let target2 = document.querySelector(trget);
        let blockUI = new KTBlockUI(target2);
        blockUI.release();
    });
}