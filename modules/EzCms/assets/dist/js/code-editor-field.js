Vue.component("code-editor-field", {
  props: ["uid", "toolbar", "model", "meta"],
  mounted: function () {
    /*
    * This HTML raw render by Razor view
    * 1. Support full Razor syntax and Razor helper
    * 2. Support Piranha service helper
    * - @WebApp
    */
    const langId = this.meta.id.toLowerCase();
    if (this.model.value == null)
      this.model.value = {
        value: "",
        proLang: langId
      };

    const editor = window.createCodeEditor('#' + this.uid, {
      language: langId,
      theme: 'github-light', // Tên theme tương ứng trong thư mục themes
      value: this.model.value.value,
    }, () => editor.textarea.addEventListener("input", () => {
      this.model.value.value = editor.value.trim();
    }));

    console.log(editor);
  },
  template: `<div :id="uid"></div>`
});
