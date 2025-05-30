using CommunityToolkit.Mvvm.ComponentModel;
using PUC.MVVM.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public partial class StudentSignUpVM : ObservableObject
    {
        private readonly IDataPool dataPool;
        public StudentSignUpVM() { }
        public StudentSignUpVM(IDataPool dataPool)
        {
            this.dataPool = dataPool;
        }

    }
}
