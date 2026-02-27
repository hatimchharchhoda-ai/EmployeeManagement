import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Employees } from '../../services/employees';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { EmployeeDetail } from '../../Models/empDetail';
import { PolicyService } from '../../services/policy-service';

@Component({
  selector: 'app-employee-list',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css',
})
export class EmployeeList implements OnInit{
  employees: EmployeeDetail[] = [];
  employeeForm!: FormGroup;
  policyList: any[] =[];
  isCreate: boolean = false;
  
  constructor(
    private fb: FormBuilder,
    private employeeService: Employees,
    private cdr: ChangeDetectorRef,
    private policyService: PolicyService,
  ) {}

  ngOnInit(): void {
    this.loadEmployees();
    this.initForm();
  }

  initForm() {
    this.employeeForm = this.fb.group({
      policyId: [0, [Validators.required, Validators.min(1)]],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', Validators.required],
      isActive: [true, Validators.required]
    });
  }
  
  loadEmployees() {
    this.employeeService.getAllEmployee().subscribe({
      next: (res) => {
        this.employees = res;
        console.log("getting api call : ",res);
        this.cdr.markForCheck();
      },
      error: (err) => {
        alert(err.error.message);
        console.error("loademployee error: ",err)
      }
    });
  }

  loadPolicies() {
    this.policyService.getAllPolicy().subscribe({
      next: (res) => {
        this.policyList = res;
        this.cdr.markForCheck;
      },
      error: (err) => {
        console.error("policy error: ", err);
        alert(err.error.message);
      }
    });
  }

  createNew() {
    this.isCreate = true;
    this.loadPolicies();
  }

  submit() {
    if (this.employeeForm.invalid) return;

    const payload = this.employeeForm.value;
    console.log(payload);
    
    this.employeeService.create(payload).subscribe({
      next: () => {
        alert('User Created Successfully');
        this.cdr.markForCheck;
      },
      error: (err) => {
        console.error('Error creating user: ', err);
      }
    });

    this.isCreate = false;
  }
}