import {Component, EventEmitter, OnInit, Output} from '@angular/core';
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {fakeAsync} from "@angular/core/testing";
import {UploadFileService} from "../_services/upload-file.service";
import { HttpEventType, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import {Api} from "../_models/api";


@Component({
  selector: 'app-file-upload',
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent implements OnInit {
  public active = true;
  selectedFiles?: FileList;
  currentFile?: File;
  progress = 0;
  message = '';
  @Output() save: EventEmitter<Api> = new EventEmitter();
  fileInfos?: Observable<any>;
  constructor(private uploadService: UploadFileService,public activeModal: NgbActiveModal) {
  }

  ngOnInit(): void {
  }

  selectFile(event:any): void {
    this.selectedFiles = event.target.files;
  }

  upload(): void {
    this.progress = 0;

    if (this.selectedFiles) {
      const file: File | null = this.selectedFiles.item(0);

      if (file) {
        this.currentFile = file;

        this.uploadService.upload(this.currentFile).subscribe({
          next: (event: any) => {
            if (event.type === HttpEventType.UploadProgress) {
              this.progress = Math.round(100 * event.loaded / event.total);
            } else if (event instanceof HttpResponse) {
              this.message = event.body.message;
              this.fileInfos = this.uploadService.getFiles();
            }
          },
          error: (err: any) => {
            console.log(err);
            this.progress = 0;

            if (err.error && err.error.message) {
              this.message = err.error.message;
            } else {
              this.message = 'Could not upload the file!';
            }

            this.currentFile = undefined;
          }
        });
      }

      this.selectedFiles = undefined;
    }
  }

  public apiForm: FormGroup = new FormGroup({
     file: new FormControl()
  });
  public onSave(e: Event): void {
     e.preventDefault();
     // this.apiForm.value.te = this.uploadForm.value.template.value;
     // this.save.emit(this.uploadForm.value);
     this.active = false;
     this.activeModal.close();
   }
   close(){
     this.activeModal.close();
  }
}

// export class FileUploadComponent implements OnInit {
//   public active = true;
//   @Output() fileUploaded= new EventEmitter<any>();
//
//   @Output() cancel: EventEmitter<any> = new EventEmitter();
//   constructor(public activeModal: NgbActiveModal) { }
//
//   ngOnInit(): void {}
//
//   public uploadForm: FormGroup = new FormGroup({
//     file: new FormControl()
//   });
//
//   public onSave(e: Event): void {
//     e.preventDefault();
//     this.uploadForm.value.templateId = this.uploadForm.value.template.value;
//     /*this.save.emit(this.uploadForm.value);*/
//     this.active = false;
//     this.activeModal.close();
//   }
//   close(){
//     this.activeModal.close();
//   }
//
//   protected readonly fakeAsync = fakeAsync;
// }
