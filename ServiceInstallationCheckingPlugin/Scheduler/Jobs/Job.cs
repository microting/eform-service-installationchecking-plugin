// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;
using Microting.InstallationCheckingBase.Infrastructure.Data;
using Microting.InstallationCheckingBase.Infrastructure.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceInstallationCheckingPlugin.Scheduler.Jobs
{
    public class Job
    {
        private readonly InstallationCheckingPnDbContext _dbContext;

        public Job(InstallationCheckingPnDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Execute()
        {
            // Get installations to be moved to removals page
            var installations = await _dbContext.Installations
                .Where(x =>
                    x.DateRemove != null &&
                    x.DateRemove < DateTime.UtcNow &&
                    x.Type == InstallationType.Installation
                ).ToListAsync();

            foreach (var installation in installations)
            {
                installation.Type = InstallationType.Removal;
                installation.State = InstallationState.NotAssigned;
//                installation.SdkCaseId = null;
//                installation.EmployeeId = null;
                
                await installation.Update(_dbContext);
            }
        }
    }
}