using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace MinBokhandelApp.Data;

public static class MinBokhandelContextFactory
{
    private const string ConnectionString =
        "Server=localhost;Database=MinBokhandel;Trusted_Connection=True;TrustServerCertificate=True;";

    public static MinBokhandelContext Create()
    {
        var options = new DbContextOptionsBuilder<MinBokhandelContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new MinBokhandelContext(options);
    }
}