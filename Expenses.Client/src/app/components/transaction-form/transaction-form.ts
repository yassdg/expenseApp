import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TransactionService } from '../../services/transaction';

@Component({
  selector: 'app-transaction-form',
  standalone:true,
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './transaction-form.html',
  styleUrls: ['./transaction-form.css'],
})
export class TransactionForm implements OnInit {

  transactionForm:FormGroup;
  incomeCategories:string[] = ['Salary', 'Freelance', 'Investment'];
  expenseCategories:string[] = ['Food', 'Transportation', 'Entertainment'];
  availableCategories:string[] = []; // pour pouvoir mettre les valeurs par défaut des listes

  editMode = false; // pour gérer la création ou modification de transaction
  transactionId?: number;

  constructor(private fb:FormBuilder, 
    private router:Router, 
    private activatedRoute: ActivatedRoute,
    private transactionService: TransactionService) {
    this.transactionForm = this.fb.group({
      type:['Expense', Validators.required],
      category:['',Validators.required],
      amount:['',[Validators.required, Validators.min(0)]]
      // createdAt:[new Date(), Validators.required]
    });
  }

  ngOnInit(): void{
    const type = this.transactionForm.get('type')?.value;
    this.onUpdateAvailableCategories(type);

    const id = this.activatedRoute.snapshot.paramMap.get("id");
    if(id){
      this.editMode = true;
      this.transactionId = +id;
      this.loadTransaction(this.transactionId);
    }
  }

  onTypeChange(){
    const type = this.transactionForm.get('type')?.value;

    this.onUpdateAvailableCategories(type);
  }
  onUpdateAvailableCategories(type:string){
    this.availableCategories = type === 'Expense' ? this.expenseCategories: this.incomeCategories;
      this.transactionForm.patchValue({category:''});
  }

  onSubmit(){
    if(this.transactionForm.valid){
      const transaction = this.transactionForm.value;

      if(this.editMode && this.transactionId){ 
        // on modifie la transaction
        this.transactionService.update(this.transactionId, transaction).subscribe({
          next: ()=>{
            this.router.navigate(['/transactions']);
          },
          error:(error) =>{
            console.log('Error - ',error);
          } 
        });
      }else{
        //on crée une transaction
        console.log(transaction);
        this.transactionService.create(transaction).subscribe({
          next: ()=>{
            this.router.navigate(['/transactions']);
          },
          error:(error) =>{
            console.log('Error - ',error);
          } 
        });
      }

     
    }
  }
  loadTransaction(id:number):void{
    this.transactionService.getById(id).subscribe({
      next:(transaction)=>{

        console.log('loadTransaction ', transaction);
        this.onUpdateAvailableCategories(transaction.type);

        this.transactionForm.patchValue({
          type:transaction.type,
          category: transaction.category,
          amount:transaction.amount,
        })

      },
      error:(error) =>{
        console.log('Error - ',error);
      }
    });
  }

  cancel(){
    this.router.navigate(['/transactions']);
  }
}
