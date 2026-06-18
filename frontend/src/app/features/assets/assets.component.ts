import { Component, OnInit, signal, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { AuthService } from '../../core/services/auth.service';
import { AssetResponse, DepartmentResponse, CategoryResponse, AssetStatus, PagedResult } from '../../core/models/uims.models';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDialogModule, MatDialog, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ToastrService } from 'ngx-toastr';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-assets',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDialogModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './assets.component.html',
  styleUrls: ['./assets.component.css']
})
export class AssetsComponent implements OnInit {
  public assets = signal<AssetResponse[]>([]);
  public totalCount = signal(0);
  public departments = signal<DepartmentResponse[]>([]);
  public categories = signal<CategoryResponse[]>([]);
  public isLoading = signal(true);
  public isSaving = signal(false);
  public isDeleting = signal(false);
  
  public filterSearch = '';
  public filterDept = '';
  public filterCat = '';
  public filterStatus = '';
  
  public isAddingAsset = signal(false);
  public isEditingAsset = signal(false);
  public editingAssetId = signal<string | null>(null);
  public assetForm: FormGroup;
  public editForm: FormGroup;

  public selectedAsset = signal<AssetResponse | null>(null);

  private readonly pageSize = 100;

  constructor(
    private apiService: ApiService,
    public authService: AuthService,
    private fb: FormBuilder,
    private toastr: ToastrService,
    private dialog: MatDialog
  ) {
    this.assetForm = this.createAssetForm();
    this.editForm = this.createAssetForm();
  }

  private createAssetForm(): FormGroup {
    return this.fb.group({
      name: ['', Validators.required],
      description: [''],
      categoryId: ['', Validators.required],
      departmentId: ['', Validators.required],
      brand: [''],
      model: [''],
      serialNumber: [''],
      purchaseCost: [0, [Validators.required, Validators.min(0)]],
      purchaseDate: [new Date().toISOString().substring(0, 10), Validators.required],
      warrantyExpiry: [new Date().toISOString().substring(0, 10), Validators.required],
      location: ['', Validators.required]
    });
  }

  ngOnInit() {
    this.loadFilters();
    this.loadAssets();
  }

  loadAssets() {
    this.isLoading.set(true);
    const params = {
      search: this.filterSearch || null,
      departmentId: this.filterDept || null,
      categoryId: this.filterCat || null,
      status: this.filterStatus || null,
      pageNumber: 1,
      pageSize: this.pageSize
    };

    this.apiService.get<PagedResult<AssetResponse>>('assets', params).subscribe({
      next: res => {
        this.assets.set(res.items ?? []);
        this.totalCount.set(res.totalCount ?? 0);
        this.isLoading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.assets.set([]);
        this.toastr.error(this.getErrorMessage(err, 'Failed to load assets'), 'Error');
      }
    });
  }

  loadFilters() {
    this.apiService.get<DepartmentResponse[]>('departments').subscribe({
      next: res => this.departments.set(res ?? []),
      error: () => this.toastr.error('Could not load departments', 'Error')
    });
    this.apiService.get<CategoryResponse[]>('categories').subscribe({
      next: res => this.categories.set(res ?? []),
      error: () => this.toastr.error('Could not load categories', 'Error')
    });
  }

  onSubmitAsset() {
    if (this.assetForm.invalid) {
      this.assetForm.markAllAsTouched();
      this.toastr.warning('Please fill in all required fields', 'Validation');
      return;
    }

    this.isSaving.set(true);
    const payload = {
      ...this.assetForm.value,
      purchaseCost: Number(this.assetForm.value.purchaseCost)
    };

    this.apiService.post<AssetResponse>('assets', payload).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.toastr.success('Asset created successfully! ✓', 'Success');
        this.isAddingAsset.set(false);
        this.assetForm.reset({
          purchaseCost: 0,
          purchaseDate: new Date().toISOString().substring(0, 10),
          warrantyExpiry: new Date().toISOString().substring(0, 10)
        });
        this.loadAssets();
      },
      error: (err: HttpErrorResponse) => {
        this.isSaving.set(false);
        this.toastr.error(this.getErrorMessage(err, 'Failed to create asset. Verify your input.'), 'Error');
      }
    });
  }

  openEditForm(asset: AssetResponse) {
    this.editingAssetId.set(asset.id);
    this.isEditingAsset.set(true);
    
    // Populate edit form with asset data
    this.editForm.patchValue({
      name: asset.name,
      description: asset.description,
      categoryId: asset.categoryId,
      departmentId: asset.departmentId,
      brand: asset.brand,
      model: asset.model,
      serialNumber: asset.serialNumber,
      purchaseCost: asset.purchaseCost,
      purchaseDate: asset.purchaseDate,
      warrantyExpiry: asset.warrantyExpiry,
      location: asset.location
    });
    
    // Close detail panel when entering edit mode
    this.closeAssetDetails();
  }

  onSubmitEditAsset() {
    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      this.toastr.warning('Please fill in all required fields', 'Validation');
      return;
    }

    const assetId = this.editingAssetId();
    if (!assetId) return;

    this.isSaving.set(true);
    const payload = {
      ...this.editForm.value,
      purchaseCost: Number(this.editForm.value.purchaseCost)
    };

    this.apiService.put<AssetResponse>(`assets/${assetId}`, payload).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.toastr.success('Asset updated successfully! ✓', 'Success');
        this.cancelEdit();
        this.loadAssets();
      },
      error: (err: HttpErrorResponse) => {
        this.isSaving.set(false);
        this.toastr.error(this.getErrorMessage(err, 'Failed to update asset. Verify your input.'), 'Error');
      }
    });
  }

  cancelEdit() {
    this.isEditingAsset.set(false);
    this.editingAssetId.set(null);
    this.editForm.reset({
      purchaseCost: 0,
      purchaseDate: new Date().toISOString().substring(0, 10),
      warrantyExpiry: new Date().toISOString().substring(0, 10)
    });
  }

  deleteAsset(asset: AssetResponse) {
    const dialogRef = this.dialog.open(ConfirmDeleteDialogComponent, {
      width: '400px',
      data: { assetName: asset.name, assetId: asset.assetId }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.isDeleting.set(true);
        this.apiService.delete<any>(`assets/${asset.id}`).subscribe({
          next: () => {
            this.isDeleting.set(false);
            this.toastr.success('Asset deleted successfully! ✓', 'Success');
            this.loadAssets();
            if (this.selectedAsset()?.id === asset.id) {
              this.closeAssetDetails();
            }
          },
          error: (err: HttpErrorResponse) => {
            this.isDeleting.set(false);
            this.toastr.error(this.getErrorMessage(err, 'Failed to delete asset'), 'Error');
          }
        });
      }
    });
  }

  showAssetDetails(asset: AssetResponse) {
    this.selectedAsset.set(asset);
  }

  closeAssetDetails() {
    this.selectedAsset.set(null);
  }

  changeStatus(asset: AssetResponse, status: string) {
    const updated = {
      name: asset.name,
      description: asset.description,
      categoryId: asset.categoryId,
      departmentId: asset.departmentId,
      purchaseDate: asset.purchaseDate,
      purchaseCost: asset.purchaseCost,
      warrantyExpiry: asset.warrantyExpiry,
      location: asset.location,
      status: status as AssetStatus,
      assignedUserId: asset.assignedUserId,
      images: asset.images,
      brand: asset.brand,
      model: asset.model,
      serialNumber: asset.serialNumber
    };

    this.apiService.put(`assets/${asset.id}`, updated).subscribe({
      next: () => {
        this.toastr.success('Asset status updated! ✓', 'Success');
        this.loadAssets();
        if (this.selectedAsset()?.id === asset.id) {
          asset.status = status as AssetStatus;
          this.selectedAsset.set(asset);
        }
      },
      error: (err: HttpErrorResponse) => {
        this.toastr.error(this.getErrorMessage(err, 'Failed to update asset status'), 'Error');
      }
    });
  }

  onFilterChange() {
    this.loadAssets();
  }

  private getErrorMessage(err: HttpErrorResponse, fallback: string): string {
    if (err.status === 0) {
      return 'Cannot reach the server. Make sure the backend is running on port 5055.';
    }
    if (err.status === 401) {
      return 'Session expired. Please log in again.';
    }
    if (err.status === 403) {
      return 'You do not have permission for this action.';
    }
    return err.error?.message || err.error?.detail || fallback;
  }
}

@Component({
  selector: 'app-confirm-delete-dialog',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatIconModule],
  template: `
    <div class="delete-dialog">
      <div class="dialog-header">
        <mat-icon class="warning-icon">warning</mat-icon>
        <h2>Delete Asset?</h2>
      </div>
      <div class="dialog-content">
        <p>Are you sure you want to delete this asset?</p>
        <div class="asset-info">
          <strong>Asset:</strong> {{ data.assetName }}
          <br>
          <strong>ID:</strong> {{ data.assetId }}
        </div>
        <p class="warning-text">⚠️ This action cannot be undone. All associated data will be permanently deleted.</p>
      </div>
      <div class="dialog-actions">
        <button mat-button (click)="onCancel()">Cancel</button>
        <button mat-raised-button color="warn" (click)="onConfirm()">Delete Permanently</button>
      </div>
    </div>
  `,
  styles: [`
    .delete-dialog {
      padding: 20px;
    }
    .dialog-header {
      display: flex;
      align-items: center;
      gap: 12px;
      margin-bottom: 20px;
    }
    .warning-icon {
      color: #ff6b6b;
      font-size: 32px;
      width: 32px;
      height: 32px;
    }
    .dialog-header h2 {
      margin: 0;
      color: #333;
      font-size: 20px;
    }
    .dialog-content {
      margin-bottom: 20px;
    }
    .dialog-content p {
      margin: 10px 0;
      color: #666;
    }
    .asset-info {
      background: #f5f5f5;
      padding: 12px;
      border-radius: 4px;
      margin: 15px 0;
      font-size: 13px;
      line-height: 1.6;
    }
    .warning-text {
      color: #ff6b6b;
      font-weight: 500;
    }
    .dialog-actions {
      display: flex;
      gap: 10px;
      justify-content: flex-end;
    }
  `]
})
export class ConfirmDeleteDialogComponent {
  constructor(
    public dialogRef: MatDialogRef<ConfirmDeleteDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { assetName: string; assetId: string }
  ) {}

  onCancel() {
    this.dialogRef.close(false);
  }

  onConfirm() {
    this.dialogRef.close(true);
  }
}
