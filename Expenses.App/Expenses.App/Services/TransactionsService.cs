using Expenses.App.Data;
using Expenses.App.Dto;
using Expenses.App.Dtos;
using Expenses.App.Models;
using Microsoft.EntityFrameworkCore;

namespace Expenses.App.Services
{
    public interface ITransactionsService
    {
        List<Transaction> GetAll(int userId);
        Transaction? GetById(int id); 
        Transaction Add(PostTransactionDto transaction, int userId);
        Transaction? Update(int id, PutTransactionDto transaction);    
        void Delete(int id);

    }
    public class TransactionsService:ITransactionsService
    {
        private readonly AppDbContext _context;

        public TransactionsService(AppDbContext context)
        {
            _context = context;
        }
        public Transaction  Add(PostTransactionDto transaction, int userId)
        {
            var newTransaction = new Transaction()
            {
                Amount = transaction.Amount,
                Type = transaction.Type,
                Category = transaction.Category,
                UpdatedAt = DateTime.Now,
                createdAt = transaction.CreatedAt,
                UserId = userId
            };
            _context.Transactions.Add(newTransaction);
            _context.SaveChanges();

            return newTransaction;
        }

        public void Delete(int id)
        {
            var transactionDb = _context.Transactions.SingleOrDefault(x => x.Id == id);
            if (transactionDb != null)
            {
                _context.Transactions.Remove(transactionDb);
                _context.SaveChanges();
            }
        }

        public List<Transaction> GetAll(int userId)
        {
            return _context.Transactions.Where(x=>x.UserId == userId).ToList();
        }

        public Transaction GetById(int id)
        {
            var transaction = _context.Transactions.SingleOrDefault(x => x.Id == id);
            return transaction;
        }

        public Transaction Update(int id, PutTransactionDto transaction)
        {
            var transactionDb = _context.Transactions.SingleOrDefault(x => x.Id == id);
            if (transactionDb != null)
            {
                transactionDb.Type = transaction.Type;
                transactionDb.Category = transaction.Category;
                transactionDb.UpdatedAt = DateTime.Now;
                transactionDb.Amount = transaction.Amount;

                _context.Transactions.Update(transactionDb);
                _context.SaveChanges();

            }
            return transactionDb;
        }
    }
}
