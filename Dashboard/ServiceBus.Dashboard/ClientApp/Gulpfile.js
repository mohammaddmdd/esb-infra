var gulp = require('gulp');
// Requires the gulp-sass plugin
var sass = require('gulp-ruby-sass');
var useref = require('gulp-useref');

gulp.task('sass', function () {
  sass('src/assets/sass/StyleESBServiceBusDashboard.scss', {
    precision: 6,
    stopOnError: true,
    cacheLocation: '',
    loadPath: ['library', '../../shared-components']
  })
    .on('error', sass.logError)
    .pipe(gulp.dest('src/assets/css'))
});
gulp.task('watch', function () {
  gulp.watch('src/assets/sass/StyleESBServiceBusDashboard.scss', ['sass']);
  // Other watchers
});
gulp.task('useref', function () {
  return gulp.src('app/*.html')
    .pipe(useref())
    .pipe(gulp.dest('dist'))
});
