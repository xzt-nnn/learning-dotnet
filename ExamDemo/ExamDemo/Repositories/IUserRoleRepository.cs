using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamDemo.Repositories
{
    public interface IUserRoleRepository
    {
        /// <summary>查询用户已绑定的角色 Id</summary>
        IList<long> GetRoleIdsByUser(long userId);

        /// <summary>全量同步用户的角色：先删后插，一次提交</summary>
        void Replace(long userId, IList<long> roleIds);
    }
}
