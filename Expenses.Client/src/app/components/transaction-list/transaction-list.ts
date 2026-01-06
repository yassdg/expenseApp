// import { Component, OnInit } from '@angular/core';
// import { Transaction } from '../../models/transaction';
// import { CommonModule,NgFor } from '@angular/common';
// import { TransactionService} from '../../services/transaction';

// @Component({
//   selector: 'app-transaction-list',
//   standalone:true,
//   imports: [CommonModule],
//   templateUrl: './transaction-list.html',
//   styleUrls: ['./transaction-list.css'],
// })


// export class TransactionList implements OnInit {
  
//   transactions: Transaction[] = [];

//   /**
//    *
//    */
//   constructor(private transactionService: TransactionService, private cd: ChangeDetectorRef) {
//     //super();
    
//   }

//   // ngOnInit(): void {
//   //   //this.loadTransactions();
//   //   this.transactionService.getAll().subscribe((data)=> this.transactions = data);

//   // }
// ngOnInit() {
//   this.transactionService.getAll().subscribe({
//     next: (res) => {
//       this.transactions = res;
//       this.cd.detectChanges();
//       console.log("Données reçues :", res);
//     },
//     error: (err) => console.error(err)
//   });
// }
//   loadTransactions():void{
//     this.transactionService.getAll().subscribe((data)=> this.transactions = data);
  
//   }

// }
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule, NgFor } from '@angular/common';
import { Transaction } from '../../models/transaction';
import { TransactionService } from '../../services/transaction';
import { Router } from '@angular/router';

@Component({
  selector: 'app-transaction-list',
  standalone: true,
  imports: [CommonModule, NgFor],
  templateUrl: './transaction-list.html',
  styleUrls: ['./transaction-list.css'],
})
export class TransactionList implements OnInit {
  transactions: Transaction[] = [];

  constructor(
    private transactionService: TransactionService,
    private cd: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions():void{
    this.transactionService.getAll().subscribe({
      next: (res) => {
        this.transactions = res;
        console.log("Données reçues :", res);
        this.cd.detectChanges(); // <--- force la mise à jour du navigateur
      },
      error: (err) => console.error(err)
    });
  }

  getTotalIncome():number{
    return this.transactions.filter(t=>t.type === 'Income').reduce((sum,t)=>sum+t.amount,0);
  }

  getTotalExpenses():number{
    return this.transactions.filter(t=>t.type === 'Expense').reduce((sum,t)=>sum+t.amount,0);
  }

  getBalance():number{
    return this.getTotalIncome() - this.getTotalExpenses();
  }

  editTransaction(transaction : Transaction){

    console.log('editTransaction - ', transaction);
    if(transaction.id){
      this.router.navigate(['/edit/',transaction.id]);
    }
  }

  deleteTransaction(transaction : Transaction){

    console.log('deleteTransaction - ', transaction);
    if(transaction.id){
      if(confirm("Are you sure you want to delete this transaction ?")){
        this.transactionService.delete(transaction.id).subscribe({
          next: () => {
            this.loadTransactions();
          },
          error: (error) => console.error(error)
          })
        }
    }
  }
}
