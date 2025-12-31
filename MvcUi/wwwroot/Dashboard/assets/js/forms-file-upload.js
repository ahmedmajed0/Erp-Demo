/**
 * File Upload
 */

'use strict';

(function () {
  if (typeof Dropzone === 'undefined') return;
  // Prevent Dropzone from auto-attaching twice (theme scripts + our script)
  Dropzone.autoDiscover = false;

  // previewTemplate: Updated Dropzone default previewTemplate
  // ! Don't change it unless you really know what you are doing
  const previewTemplate = `<div class="dz-preview dz-file-preview">
<div class="dz-details">
  <div class="dz-thumbnail">
    <img data-dz-thumbnail>
    <span class="dz-nopreview">No preview</span>
    <div class="dz-success-mark"></div>
    <div class="dz-error-mark"></div>
    <div class="dz-error-message"><span data-dz-errormessage></span></div>
    <div class="progress">
      <div class="progress-bar progress-bar-primary" role="progressbar" aria-valuemin="0" aria-valuemax="100" data-dz-uploadprogress></div>
    </div>
  </div>
  <div class="dz-filename" data-dz-name></div>
  <div class="dz-size" data-dz-size></div>
</div>
</div>`;

  // ? Start your code from here

  // Basic Dropzone
  // --------------------------------------------------------------------
  const dropzoneBasic = document.querySelector('#dropzone-basic');
  if (dropzoneBasic) {
    if (dropzoneBasic.dropzone) return;
    const myDropzone = new Dropzone(dropzoneBasic, {
      url: dropzoneBasic.getAttribute('action') || dropzoneBasic.getAttribute('data-url') || '/upload',
      previewTemplate: previewTemplate,
      parallelUploads: 1,
      maxFilesize: 5,
      addRemoveLinks: true,
      maxFiles: 1
    });
  }

  // Multiple Dropzone
  // --------------------------------------------------------------------
  const dropzoneMulti = document.querySelector('#dropzone-multi');
  if (dropzoneMulti) {
    if (dropzoneMulti.dropzone) return;
    const myDropzoneMulti = new Dropzone(dropzoneMulti, {
      url: dropzoneMulti.getAttribute('action') || dropzoneMulti.getAttribute('data-url') || '/upload',
      previewTemplate: previewTemplate,
      parallelUploads: 1,
      maxFilesize: 5,
      maxFiles: 6,
      addRemoveLinks: true,
      acceptedFiles: '.pdf,.jpg,.jpeg,.png,.doc,.docx,.xls,.xlsx',
      dictMaxFilesExceeded: 'You can upload up to 6 files only',
      dictFileTooBig: 'File is too big ({{filesize}}MB). Max allowed size: {{maxFilesize}}MB.'
    });

    myDropzoneMulti.on('maxfilesexceeded', function (file) {
      this.removeFile(file);
      const msg = this.options.dictMaxFilesExceeded || 'You can upload up to 6 files only';
      if (typeof toastr !== 'undefined') toastr.warning(msg);
      else alert(msg);
    });

    // Covers: invalid file type, too big, server errors, etc.
    myDropzoneMulti.on('error', function (file, errorMessage) {
      const msg = (typeof errorMessage === 'string' && errorMessage)
        ? errorMessage
        : 'Upload failed';
      if (typeof toastr !== 'undefined') toastr.error(msg);
    });
  }
})();
