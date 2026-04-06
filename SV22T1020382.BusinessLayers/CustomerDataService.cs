using SV22T1020382.BusinessLayers;
using SV22T1020382.Models.Partner;
using SV22T1020382.Shop.AppCodes;

public static class CustomerDataService
{
    private static readonly CustomerRepository db =
        new CustomerRepository(Configuration.ConnectionString);

    // LOGIN
    public static async Task<Customer?> Login(string email, string password)
    {
        var user = await db.GetByEmailAsync(email);

        if (user != null)
        {
            var hash = CryptHelper.HashMD5(password);

            Console.WriteLine("DB pass: " + user.Password);
            Console.WriteLine("Input MD5: " + hash);

            if (user.Password == hash)
                return user;
        }

        return null;
    }

    // REGISTER
    public static async Task<string> Register(Customer c)
    {
        if (await db.EmailExists(c.Email))
            return "Email đã tồn tại";

        c.Password = CryptHelper.HashMD5(c.Password);

        await db.AddAsync1(c);
        return "";
    }

    // CHANGE PASSWORD
    public static async Task<bool> ChangePassword(int id, string newPass)
    {
        string hash = CryptHelper.HashMD5(newPass);
        return await db.UpdatePassword(id, hash);
    }

    public static async Task<bool> UpdateProfile(Customer model)
    {
        return await db.UpdateProfile(model);
    }
}