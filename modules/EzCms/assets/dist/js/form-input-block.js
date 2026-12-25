Vue.component("form-input-block", {
    props: ["uid", "toolbar", "model"],
    data: () => ({
        inputTypes: ["text", "email", "date", "tel", "number", "radio", "checkbox", "textarea", "select"],
        value: {
            type: "text",
            label: "",
            option: '{"required": true}'
        }
    }),
    methods: {
        chooseTab: function (e) {
            this.activeTab = e.meta.id;
        }
    },
    computed: {

    },
    mounted: function () {
        if (this.model.body.value)
            this.value = this.model.body.value;
    },
    template:`
    <div>
        <div class="form-group col-sm-12">
            <input :name="uid+'type'" list="input-types" class="form-control" placeholder="Input type" v-model="value.type">
            <datalist id="input-types">
              <option v-for="t in inputTypes" :value="t"></option>
            </datalist>
        </div>
        <div class="form-group col-sm-12">
            <input :name="uid+'label'" class="form-control" placeholder="Label" v-model="value.label">
        </div>
        <div class="form-group col-sm-12">
            <textarea :name="uid+'option'" class="form-control" v-model="value.option"></textarea>
        </div>
    </div>`
});
