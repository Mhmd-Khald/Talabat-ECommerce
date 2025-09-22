using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Identity;

namespace Talabat.Repository.Identity
{
	public static class AppIdentityDbContextSeed
	{
		public static async Task SeedUserAsync(this UserManager<AppUser> userManager)
		{
			if(!userManager.Users.Any())
			{
				var useer = new AppUser()
				{
					DisplayName="Mohamed Khaled",
					Email="mhmdkhald.Dev@gmail.com",
					UserName="Mohamed Khaled",
					PhoneNumber="01144300867"  
				};
				await userManager.CreateAsync(useer,"Pa$$word");
			}
		}
	}
}
