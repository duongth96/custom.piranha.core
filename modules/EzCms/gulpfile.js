const gulp = require('gulp');
const { gulpEsbuild } = require('gulp-esbuild');


var lib = {
    name: "ezcms-libs.bundle.js",
    items: [
        "./node_modules/prism-code-editor/dist/index.js"
    ]
}

gulp.task("lib-js", function (done) {
    gulp.src(lib.items)
        .pipe(gulpEsbuild({
            outfile: lib.name,
            bundle: true,
        }))
        .pipe(gulp.dest('./assets/dist/libs'));
    done();
});


gulp.task("serve", gulp.parallel(["lib-js"]));
gulp.task("default", gulp.series("serve"));
