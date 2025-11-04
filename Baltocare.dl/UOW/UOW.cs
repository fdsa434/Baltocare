using Baltocare.dl.contexsts;
using Baltocare.dl.Reposatory.AdminRepo;
using Baltocare.dl.Reposatory.Atendancerepo;
using Baltocare.dl.Reposatory.Customerrepo;
using Baltocare.dl.Reposatory.DailyRevenuerepo;
using Baltocare.dl.Reposatory.Employeerepo;
using Baltocare.dl.Reposatory.Genericrepo;
using Baltocare.dl.Reposatory.InventoryTransactionrepo;
using Baltocare.dl.Reposatory.product;
using Baltocare.dl.Reposatory.PurshaseItemsrepo;
using Baltocare.dl.Reposatory.Purshasrepo;
using Baltocare.dl.Reposatory.reterns;
using Baltocare.dl.Reposatory.ReturnItemsrepo;
using Baltocare.dl.Reposatory.SalesItems;
using Baltocare.dl.Reposatory.sell;
using Baltocare.dl.Reposatory.Supplierrepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.UOW
{
    public class UOW : IUOW
    {
        private readonly baltocontexst b;

        public UOW(baltocontexst b)
        {
            this.b = b;
            adminrepo = new Adminrepo(b);
            attendanceRepo = new Atendancerepo(b);
            customerRepo = new CustomerRepo(b);
            DailyRevenuerepo = new DailyRevenuerepo(b);
            employeerepo = new Employeerepo(b);
            transactionrepo = new InventoryTransactionrepo(b);
            productrepo = new Productrepo(b);
            purshaseitemrepo = new PurshaseItemrepo(b);
            purshaserepo = new PurshaseRepo(b);
            returnrepo = new returnrepo(b);
            returnitemrepo = new returnitemRepo(b);
            sellrepo = new Salerepo(b);
            saleitemrepo = new Saleitemsrepo(b);
            supplierrepo = new Supplierrepo(b);


        }
        public Iadminrepo adminrepo { get ; set ; }
        public IattendanceRepo attendanceRepo { get ; set ; }
        public IcustomerRepo customerRepo { get ; set; }
        public IDailyRevenuerepo DailyRevenuerepo { get; set; }
        public Iemployeerepo employeerepo { get ; set ; }
        public IInventoryTransactionrepo transactionrepo { get ; set; }
        public Iproductrepo productrepo { get; set; }
        public Ipurshaeitemrepo purshaseitemrepo { get ; set ; }
        public IpurshaseRepo purshaserepo { get ; set ; }
        public IreturnRepo returnrepo { get; set ; }
        public IreturnitemRepo returnitemrepo { get; set ; }
        public IsellRepo sellrepo { get ; set ; }
        public Isaleitemsrepo saleitemrepo { get ; set ; }
        public IsupplierRepo supplierrepo { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int cmoplete()
        {
            return b.SaveChanges();
        }
    }
}
