const { src, dest, series } = require('gulp');
const esbuild = require('esbuild');

async function buildJsLibs() {
  await esbuild.build({
    entryPoints: ['assets/src/main.js'], 
    bundle: true,                             
    minify: true,                            
    format: 'iife',                          
    outfile: 'assets/dist/js/all-libs.min.js',   
  });
}

function copyEditorThemes() {
  return src('node_modules/prism-code-editor/dist/themes/*.css')
    .pipe(dest('assets/dist/css/themes'));
}

exports.buildEditor = series(buildJsLibs, copyEditorThemes);
exports.default = exports.buildEditor;
