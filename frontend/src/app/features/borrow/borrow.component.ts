import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { AuthService } from '../../core/services/auth.service';
import { BorrowResponse, AssetResponse } from '../../core/models/uims.models';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-borrow',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule
  ],
  templateUrl: './borrow.component.html',
  styleUrls: ['./borrow.component.css']
})
export class BorrowComponent implements OnInit {
  public borrowRecords = signal<BorrowResponse[]>([]);
  public availableAssets = signal<AssetResponse[]>([]);

  // Request Form
  public isRequesting = signal(false);
  public requestForm: FormGroup;

  constructor(
    private apiService: ApiService,
    public authService: AuthService,
    private fb: FormBuilder,
    private toastr: ToastrService
  ) {
    this.requestForm = this.fb.group({
      assetId: ['', Validators.required],
      dueDate: [new Date().toISOString().substring(0, 10), Validators.required],
      remarks: ['']
    });
  }

  ngOnInit() {
    this.loadRecords();
    this.loadAvailableAssets();
  }

  loadRecords() {
    this.apiService.get<BorrowResponse[]>('borrow').subscribe(res => {
      this.borrowRecords.set(res);
    });
  }

  loadAvailableAssets() {
    // Load all available assets to borrow
    const params = { status: 'Available' };
    this.apiService.get<{ items: AssetResponse[] }>('assets', params).subscribe(res => {
      this.availableAssets.set(res.items);
    });
  }

  onSubmitRequest() {
    if (this.requestForm.invalid) return;

    this.apiService.post<BorrowResponse>('borrow/request', this.requestForm.value).subscribe({
      next: () => {
        this.toastr.success('Borrow request submitted successfully!', 'Success');
        this.isRequesting.set(false);
        this.requestForm.reset({ dueDate: new Date().toISOString().substring(0, 10) });
        this.loadRecords();
      },
      error: () => this.toastr.error('Failed to submit borrow request', 'Error')
    });
  }

  approveRequest(r: BorrowResponse) {
    this.apiService.put(`borrow/${r.id}/approve`, {}).subscribe({
      next: () => {
        this.toastr.success('Borrow request approved!', 'Success');
        this.loadRecords();
      },
      error: () => this.toastr.error('Failed to approve request', 'Error')
    });
  }

  issueItem(r: BorrowResponse) {
    this.apiService.put(`borrow/${r.id}/issue`, {}).subscribe({
      next: () => {
        this.toastr.success('Asset issued successfully to borrower!', 'Success');
        this.loadRecords();
      },
      error: () => this.toastr.error('Failed to issue item', 'Error')
    });
  }

  returnItem(r: BorrowResponse) {
    this.apiService.put(`borrow/${r.id}/return`, { fine: 0, remarks: 'Returned on time' }).subscribe({
      next: () => {
        this.toastr.success('Asset returned successfully. Status updated to Available.', 'Success');
        this.loadRecords();
        this.loadAvailableAssets();
      },
      error: () => this.toastr.error('Failed to process asset return', 'Error')
    });
  }
}
