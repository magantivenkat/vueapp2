export const FILE_UPLOAD_SETTINGS = {
  LOGO: {
    allowedExtensions: ['.jpg', '.jpeg', '.png'],
    allowedMimeTypes: ['image/jpeg', 'image/jpg', 'image/png'],
    maxSizeInBytes: 5 * 1024 * 1024, // 5MB
    maxSizeLabel: '5MB'
  },
};

export const LOGO_SETTINGS = FILE_UPLOAD_SETTINGS.LOGO;