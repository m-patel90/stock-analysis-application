import { Component } from '@angular/core';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-upload',
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss']
})
export class UploadComponent {
  symbol = '';
  fileType = '';
  file?: File;
  uploaded: any[] = [];

  constructor(private api: ApiService) {}

  onFile(e: any) {
    this.file = e.target.files[0];
  }

  upload() {
    if (!this.symbol || !this.file) return;
    this.api.upload(this.symbol, this.fileType, this.file).subscribe(res => {
      this.uploaded.unshift(res);
    });
  }
}
