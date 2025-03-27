using CommunityToolkit.Mvvm.ComponentModel;
using PUC.MVVM.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.EnteViewModels
{
    public partial class EnteSignUpVM : ObservableObject
    {
        private readonly IDataPool dataPool;

        public EnteSignUpVM() { }
        public EnteSignUpVM(IDataPool dataPool)
        {
            this.dataPool = dataPool;
        }
    }
}
