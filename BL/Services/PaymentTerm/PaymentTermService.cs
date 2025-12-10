using BL.Contracts.IMapper;
using BL.Contracts.Services.Category;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Category;
using Domains.Entities.PaymentTerm;
using Serilog;
using Shared.DTOs.Category;
using Shared.PaymentTerm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.PaymentTerm
{
    public class PaymentTermService : BaseService<TbPaymentTerm, PaymentTermDto>, IPaymentTermService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbPaymentTerm> _baseRepository;


        public PaymentTermService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbPaymentTerm> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }
    }
    }
