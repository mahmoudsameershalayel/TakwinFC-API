using AutoMapper;
using MediatR;
using Takwin.Data.DBEntities;
using TakwinFC.Contracts;
using TakwinFC.Data.DBEntities;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerDocumentCommand;

/// <summary>
/// Handler for uploading a player document.
/// </summary>
public class UploadPlayerDocumentHandler : IRequestHandler<UploadPlayerDocumentCommand, ResponseResult<PlayerDocumentDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;
    private readonly IFileStorageService _fileStorageService;

    public UploadPlayerDocumentHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService,
        IFileStorageService fileStorageService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
        _fileStorageService = fileStorageService;
    }

    public async Task<ResponseResult<PlayerDocumentDto>> Handle(UploadPlayerDocumentCommand request, CancellationToken cancellationToken)
    {
        var player = await _repositoryManager.Player.GetPlayerByIdAsync(request.PlayerId);
        if (player == null)
            return ResponseResult<PlayerDocumentDto>.NotFound(_localizationService.GetLocalizedString("PlayerNotFound"));

        // Validate file
        if (request.File == null || request.File.Length == 0)
        {
            return ResponseResult<PlayerDocumentDto>.BadRequest(
                _localizationService.GetLocalizedString("NoFileProvided"));
        }

        // Validate file size (max 10MB for documents)
        const long maxFileSize = 10 * 1024 * 1024;
        if (request.File.Length > maxFileSize)
        {
            return ResponseResult<PlayerDocumentDto>.BadRequest(
                _localizationService.GetLocalizedString("FileSizeExceedsLimit"));
        }

        // Validate file type (documents only)
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
        var fileExtension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return ResponseResult<PlayerDocumentDto>.BadRequest(
                _localizationService.GetLocalizedString("InvalidFileType"));
        }

        // Validate document type enum
        if (!Enum.IsDefined(typeof(DocumentType), request.DocumentType))
        {
            return ResponseResult<PlayerDocumentDto>.BadRequest(
                _localizationService.GetLocalizedString("InvalidDocumentType"));
        }

        // Upload document (use UploadPdfAsync for PDFs, UploadFileAsync for others)
        var documentType = (DocumentType)request.DocumentType;
        var folderPath = $"players/{player.AcademyId}/documents";
        string filePath;

        if (fileExtension == ".pdf")
        {
            filePath = await _fileStorageService.UploadPdfAsync(request.File, folderPath);
        }
        else
        {
            filePath = await _fileStorageService.UploadFileAsync(request.File, folderPath);
        }

        // Create document record
        var document = new Document
        {
            PlayerId = request.PlayerId,
            FileName = request.File.FileName,
            FilePath = filePath,
            DocumentType = documentType.ToString(),
            DocumentTypeEnum = documentType,
            UploadedAt = DateTime.UtcNow,
        };

        _repositoryManager.Document.CreateDocument(document);
        await _repositoryManager.SaveAsync();

        // Reload document with uploader details
        var createdDocument = await _repositoryManager.Document.GetDocumentByIdWithDetailsAsync(document.Id);
        var documentDto = _mapper.Map<PlayerDocumentDto>(createdDocument);

        return ResponseResult<PlayerDocumentDto>.Success(
            documentDto,
            _localizationService.GetLocalizedString("PlayerDocumentUploadedSuccessfully"));
    }
}
