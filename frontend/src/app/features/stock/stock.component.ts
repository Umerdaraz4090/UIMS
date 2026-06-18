import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { AuthService } from '../../core/services/auth.service';
import { StockResponse, DepartmentResponse, CategoryResponse, PagedResult } from '../../core/models/uims.models';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ToastrService } from 'ngx-toastr';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-stock',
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
    MatProgressSpinnerModule
  ],
  templateUrl: './stock.component.html',
  styleUrls: ['./stock.component.css']
})
export class StockComponent implements OnInit {
  public stockItems = signal<StockResponse[]>([]);
  public totalCount = signal(0);
  public departments = signal<DepartmentResponse[]>([]);
  public categories = signal<CategoryResponse[]>([]);
  public isLoading = signal(true);
  public isSaving = signal(false);

  public isAddingItem = signal(false);
  public stockForm: FormGroup;

  public selectedItem = signal<StockResponse | null>(null);
  public restockAmount = 0;

  private readonly pageSize = 100;

  constructor(
    private apiService: ApiService,
    public authService: AuthService,
    private fb: FormBuilder,
    private toastr: ToastrService
  ) {
    this.stockForm = this.fb.group({
      name: ['', Validators.required],
      categoryId: ['', Validators.required],
      departmentId: ['', Validators.required],
      quantity: [0, [Validators.required, Validators.min(0)]],
      minimumLevel: [20, [Validators.required, Validators.min(0)]],
      unit: ['pieces', Validators.required],
      location: ['']
    });
  }

  ngOnInit() {
    this.loadFilters();
    this.loadStock();
  }

  loadStock() {
    this.isLoading.set(true);
    this.apiService.get<PagedResult<StockResponse>>('stock', { pageNumber: 1, pageSize: this.pageSize }).subscribe({
      next: res => {
        this.stockItems.set(res.items ?? []);
        this.totalCount.set(res.totalCount ?? 0);
        this.isLoading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.stockItems.set([]);
        this.toastr.error(this.getErrorMessage(err, 'Failed to load stock items'), 'Error');
      }
    });
  }

  loadFilters() {
    this.apiService.get<DepartmentResponse[]>('departments').subscribe({
      next: res => this.departments.set(res ?? []),
      error: () => this.toastr.error('Could not load departments for the form', 'Error')
    });
    this.apiService.get<CategoryResponse[]>('categories').subscribe({
      next: res => this.categories.set(res ?? []),
      error: () => this.toastr.error('Could not load categories for the form', 'Error')
    });
  }

  onSubmitStock() {
    if (this.stockForm.invalid) {
      this.stockForm.markAllAsTouched();
      this.toastr.warning('Please fill in all required fields', 'Validation');
      return;
    }

    this.isSaving.set(true);
    const payload = {
      ...this.stockForm.value,
      quantity: Number(this.stockForm.value.quantity),
      minimumLevel: Number(this.stockForm.value.minimumLevel)
    };

    this.apiService.post<StockResponse>('stock', payload).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.toastr.success('Stock item added successfully!', 'Success');
        this.isAddingItem.set(false);
        this.stockForm.reset({ quantity: 0, minimumLevel: 20, unit: 'pieces' });
        this.loadStock();
      },
      error: (err: HttpErrorResponse) => {
        this.isSaving.set(false);
        this.toastr.error(this.getErrorMessage(err, 'Failed to create stock item'), 'Error');
      }
    });
  }

  selectItemForRestock(item: StockResponse) {
    this.selectedItem.set(item);
    this.restockAmount = 0;
  }

  submitRestock() {
    const item = this.selectedItem();
    if (!item || this.restockAmount === 0) return;

    this.apiService.put(`stock/${item.id}/update-quantity`, { quantity: this.restockAmount }).subscribe({
      next: () => {
        this.toastr.success('Stock level updated successfully!', 'Success');
        this.selectedItem.set(null);
        this.loadStock();
      },
      error: (err: HttpErrorResponse) => {
        this.toastr.error(this.getErrorMessage(err, 'Failed to update stock quantity'), 'Error');
      }
    });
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
