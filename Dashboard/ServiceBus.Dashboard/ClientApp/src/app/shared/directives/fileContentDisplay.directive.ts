import { Directive, OnInit, Input, Output, EventEmitter, HostListener } from '@angular/core';
import { NgForm } from "@angular/forms";


@Directive({
  selector: '[ngFileSelect]'
})
export class FileContentDisplayDirective {
  base64CertificateFile: string;
  errors: Array<string> = [];
  @Input() fileExt: string = "Txt,json,cer,cert,crt,xml, cs";
  @Input() maxSize: number = 5; // 5MB
  @Input() typeOutput: string = "Txt,byteArray"
  @Output() outPutFile: EventEmitter<any> = new EventEmitter();

  ngOnInit() { }

  _handleReaderLoaded(readerEvt) {
    var binaryString = readerEvt.target.result;
    this.base64CertificateFile = btoa(binaryString);
  }

  setOutputFile(value) {
    this.outPutFile = value;
  }


  onFileChange(event) {
    this.errors = [];
    let files = event.target.files;
    const fileClick = event.target;
    var file = files[0];
    var outputFile = this.outPutFile;
    if (fileClick.value.length)
      if (files && file && this.isValidFiles(files)) {
        const reader = new FileReader();
        if (this.typeOutput == "byteArray") {
          reader.readAsArrayBuffer(file);
        }
        else {
          reader.readAsText(file)
        }
        reader.onload = function (e) {
          outputFile.emit(reader.result);
        }
      }
      else
        alert("خطایی در دریافت اطلاعات روی داد.")
  }

  @HostListener('change', ['$event']) onChange(event) {
    event.preventDefault();
    this.onFileChange(event)
  }

  private isValidFiles(files) {
    this.isValidFileExtension(files);
    return this.errors.length === 0;
  }

  private isValidFileExtension(files) {
    // Make array of file extensions
    var extensions = (this.fileExt.split(','))
      .map(function (x) { return x.toLocaleUpperCase().trim() });

    for (var i = 0; i < files.length; i++) {
      // Get file extension
      var ext = files[i].name.toUpperCase().split('.').pop() || files[i].name;
      // Check the extension exists
      var exists = extensions.includes(ext);
      if (!exists) {
        this.errors.push("Error (Extension): " + files[i].name);
      }
      // Check file size
      this.isValidFileSize(files[i]);
    }
  }

  private isValidFileSize(file) {
    var fileSizeinMB = file.size / (1024 * 1000);
    var size = Math.round(fileSizeinMB * 100) / 100; // convert upto 2 decimal place
    if (size > this.maxSize)
      this.errors.push("Error (File Size): " + file.name + ": exceed file size limit of " + this.maxSize + "MB ( " + size + "MB )");
  }
}
