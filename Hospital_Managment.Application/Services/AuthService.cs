using System;

public class AuthService
{
    private readonly AppContext _db;
    public AuthService(AppContext db)
    {
        _db = db;
    }

}