using DataAccessLayer.byzaDbContext;
using DataAccessLayer.Contracts;
using EntityLayer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class SellerRepository : DataRepository<Seller>, ISellerRepository
    {
        private readonly ByzadbContext _context;

        public SellerRepository(ByzadbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Products>> GetProductsBySellerIdAsync(int sellerId)
        {

            return await _context.Products.Where(p => p.SellerId == sellerId).ToListAsync();
                                
        }

        public async Task<Seller?> GetSellerByUserId(int id)
        {
            var seller= await _context.Sellers.FirstOrDefaultAsync(x => x.UserId == id);
            return seller;
        }

        public async Task<int> RegisterSellerAsync(Seller entity)
        {
            var sellerId=await AddAsync(entity);
            return sellerId;
        }
    }
}

